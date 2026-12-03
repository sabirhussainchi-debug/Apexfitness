using ApexFitness.Data;
using ApexFitness.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace ApexFitness.Controllers
{
    // Only the Super Admin can manage gyms — this is the platform-owner side,
    // completely separate from any single gym's own dashboard.
    [Authorize(Roles = "SuperAdmin")]
    public class SuperAdminController : Controller
    {
        private readonly ApplicationDbContext _db;
        private readonly UserManager<ApplicationUser> _userManager;

        public SuperAdminController(ApplicationDbContext db, UserManager<ApplicationUser> userManager)
        {
            _db = db;
            _userManager = userManager;
        }

        // Loads the plan-template dropdown used on CreateGym
        private async Task LoadPlansDropdown(int? selectedId = null)
        {
            var plans = await _db.SubscriptionPlans.OrderBy(p => p.Price).ToListAsync();
            ViewBag.SubscriptionPlans = new SelectList(
                plans.Select(p => new
                {
                    p.Id,
                    Display = $"{p.Name} — Rs {p.Price:N0} / {p.DurationInDays} days / {p.MaxMembers} members"
                }),
                "Id", "Display", selectedId);
        }

        // GET: /SuperAdmin/Index — list every gym, with search + status/plan filter & full SaaS metrics
        public async Task<IActionResult> Index(string? q, string? status, string? plan)
        {
            ViewData["Title"] = "All Gyms Dashboard";

            var gyms = await _db.Gyms.ToListAsync();

            // --- SaaS Dashboard Metrics Calculation ---
            ViewBag.TotalGyms = gyms.Count;
            ViewBag.ActiveGyms = gyms.Count(g => g.Status == GymStatus.Active);
            ViewBag.TrialGyms = gyms.Count(g => g.Status == GymStatus.Trial || g.Plan == SubscriptionPlan.Trial);
            ViewBag.ExpiredSubscriptions = gyms.Count(g => g.Status == GymStatus.Expired || g.ExpiryDate < DateTime.UtcNow);
            ViewBag.SuspendedGyms = gyms.Count(g => g.Status == GymStatus.Suspended);

            // Financial calculations
            ViewBag.MonthlyRevenue = gyms.Where(g => g.Status == GymStatus.Active && g.Plan == SubscriptionPlan.Monthly).Sum(g => 50m);
            ViewBag.YearlyRevenue = gyms.Where(g => g.Status == GymStatus.Active && g.Plan == SubscriptionPlan.Yearly).Sum(g => 500m);
            ViewBag.NewGymsThisMonth = gyms.Count(g => g.CreatedAt >= DateTime.UtcNow.AddDays(-30));
            ViewBag.ExpiringSoonCount = gyms.Count(g => g.ExpiryDate > DateTime.UtcNow && g.ExpiryDate <= DateTime.UtcNow.AddDays(7));

            var query = _db.Gyms.AsQueryable();

            if (!string.IsNullOrEmpty(q))
                query = query.Where(g => g.Name.Contains(q) || g.OwnerName.Contains(q) || g.Email.Contains(q));

            if (!string.IsNullOrEmpty(status) && Enum.TryParse<GymStatus>(status, out var statusEnum))
                query = query.Where(g => g.Status == statusEnum);

            if (!string.IsNullOrEmpty(plan) && Enum.TryParse<SubscriptionPlan>(plan, out var planEnum))
                query = query.Where(g => g.Plan == planEnum);

            ViewBag.Query = q;
            ViewBag.StatusFilter = status;
            ViewBag.PlanFilter = plan;

            var filteredGyms = await query.OrderByDescending(g => g.CreatedAt).ToListAsync();
            return View(filteredGyms);
        }

        // GET: /SuperAdmin/Subscriptions — view platform subscriptions
        public async Task<IActionResult> Subscriptions()
        {
            ViewData["Title"] = "Platform Subscriptions";

            var gyms = await _db.Gyms.OrderByDescending(g => g.CreatedAt).ToListAsync();

            // Calculate estimated monthly revenue based on their plan type
            decimal totalRevenue = gyms.Where(g => g.Status == GymStatus.Active).Sum(g => g.Plan switch
            {
                SubscriptionPlan.Monthly => 50m,
                SubscriptionPlan.Professional => 150m,
                SubscriptionPlan.Yearly => 500m,
                SubscriptionPlan.Lifetime => 1000m,
                _ => 0m
            });

            var viewModel = new SuperAdminSubscriptionsViewModel
            {
                Gyms = gyms,
                TotalMonthlyRecurringRevenue = totalRevenue,
                ActiveSubscriptionsCount = gyms.Count(g => g.Status == GymStatus.Active),
                ExpiredSubscriptionsCount = gyms.Count(g => g.ExpiryDate < DateTime.UtcNow)
            };

            return View(viewModel);
        }

        // GET: /SuperAdmin/GymDetails/5 — read-only overview of one gym
        public async Task<IActionResult> GymDetails(int id)
        {
            var gym = await _db.Gyms.FindAsync(id);
            if (gym == null) return NotFound();

            ViewData["Title"] = gym.Name;

            ViewBag.MemberCount = await _db.Members.CountAsync(m => m.GymId == id && !m.IsDeleted);
            ViewBag.TrainerCount = await _db.Trainers.CountAsync(t => t.GymId == id);
            ViewBag.TotalRevenue = await _db.Payments.Where(p => p.GymId == id).SumAsync(p => (decimal?)p.Amount) ?? 0;
            ViewBag.OwnerAccountExists = await _db.Users.AnyAsync(u => u.GymId == id);

            return View(gym);
        }

        // GET: /SuperAdmin/CreateGym
        public async Task<IActionResult> CreateGym()
        {
            ViewData["Title"] = "Create New Gym";
            await LoadPlansDropdown();
            return View(new CreateGymViewModel());
        }

        // POST: /SuperAdmin/CreateGym
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateGym(CreateGymViewModel model)
        {
            ViewData["Title"] = "Create New Gym";

            if (!ModelState.IsValid)
            {
                await LoadPlansDropdown(model.SubscriptionPlanId);
                return View(model);
            }

            if (await _userManager.FindByEmailAsync(model.OwnerEmail) != null)
            {
                ModelState.AddModelError(string.Empty, "An owner account with this email already exists.");
                await LoadPlansDropdown(model.SubscriptionPlanId);
                return View(model);
            }

            var selectedPlan = await _db.SubscriptionPlans.FindAsync(model.SubscriptionPlanId);
            if (selectedPlan == null)
            {
                ModelState.AddModelError(string.Empty, "Please select a valid subscription plan.");
                await LoadPlansDropdown(model.SubscriptionPlanId);
                return View(model);
            }

            var gym = new Gym
            {
                Name = model.Name,
                OwnerName = $"{model.OwnerFirstName} {model.OwnerLastName}",
                Email = model.Email,
                Phone = model.Phone,
                Address = model.Address,
                City = model.City,
                Country = model.Country,
                OpeningTime = model.OpeningTime,
                ClosingTime = model.ClosingTime,
                GymLogo = model.GymLogo,
                Website = model.Website,
                Description = model.Description,
                PostalCode = model.PostalCode,
                BusinessNumber = model.BusinessNumber,
                SubscriptionPlanId = selectedPlan.Id,
                MaxMembers = selectedPlan.MaxMembers,
                StartDate = DateTime.UtcNow,
                ExpiryDate = DateTime.UtcNow.AddDays(selectedPlan.DurationInDays),
                Plan = selectedPlan.DurationInDays switch
                {
                    <= 14 => SubscriptionPlan.Trial,
                    <= 31 => SubscriptionPlan.Monthly,
                    <= 100 => SubscriptionPlan.Professional,
                    <= 370 => SubscriptionPlan.Yearly,
                    _ => SubscriptionPlan.Lifetime
                },
                Status = selectedPlan.DurationInDays <= 14 ? GymStatus.Trial : GymStatus.Active
            };

            _db.Gyms.Add(gym);
            await _db.SaveChangesAsync();

            var owner = new ApplicationUser
            {
                UserName = model.OwnerUsername,
                Email = model.OwnerEmail,
                FullName = $"{model.OwnerFirstName} {model.OwnerLastName}",
                EmailConfirmed = true,
                GymId = gym.Id
            };

            var result = await _userManager.CreateAsync(owner, model.OwnerPassword);
            if (!result.Succeeded)
            {
                _db.Gyms.Remove(gym);
                await _db.SaveChangesAsync();

                foreach (var error in result.Errors)
                    ModelState.AddModelError(string.Empty, error.Description);

                await LoadPlansDropdown(model.SubscriptionPlanId);
                return View(model);
            }

            await _userManager.AddToRoleAsync(owner, "GymOwner");

            TempData["Success"] = $"Gym '{gym.Name}' successfully created. Login credentials sent to {model.OwnerEmail}.";
            return RedirectToAction(nameof(Index));
        }

        // GET: /SuperAdmin/EditGym/5
        public async Task<IActionResult> EditGym(int id)
        {
            var gym = await _db.Gyms.FindAsync(id);
            if (gym == null) return NotFound();

            ViewData["Title"] = $"Edit {gym.Name}";

            var model = new EditGymViewModel
            {
                Name = gym.Name,
                OwnerName = gym.OwnerName,
                Email = gym.Email,
                Phone = gym.Phone,
                Address = gym.Address,
                City = gym.City,
                Country = gym.Country,
                Plan = gym.Plan,
                ExpiryDate = gym.ExpiryDate,
                MaxMembers = gym.MaxMembers,
                Status = gym.Status
            };

            ViewBag.GymId = gym.Id;
            return View(model);
        }

        // POST: /SuperAdmin/EditGym/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditGym(int id, EditGymViewModel model)
        {
            var gym = await _db.Gyms.FindAsync(id);
            if (gym == null) return NotFound();

            ViewData["Title"] = $"Edit {gym.Name}";

            if (!ModelState.IsValid)
            {
                ViewBag.GymId = id;
                return View(model);
            }

            gym.Name = model.Name;
            gym.OwnerName = model.OwnerName;
            gym.Email = model.Email;
            gym.Phone = model.Phone;
            gym.Address = model.Address;
            gym.City = model.City;
            gym.Country = model.Country;
            gym.Plan = model.Plan;
            gym.ExpiryDate = model.ExpiryDate;
            gym.MaxMembers = model.MaxMembers;
            gym.Status = model.Status;

            await _db.SaveChangesAsync();

            TempData["Success"] = $"{gym.Name} was updated successfully.";
            return RedirectToAction(nameof(Index));
        }

        // POST: /SuperAdmin/ToggleStatus/5 — suspend or reactivate a gym
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleStatus(int id)
        {
            var gym = await _db.Gyms.FindAsync(id);
            if (gym == null) return NotFound();

            gym.Status = gym.Status == GymStatus.Active ? GymStatus.Suspended : GymStatus.Active;
            await _db.SaveChangesAsync();

            TempData["Success"] = $"{gym.Name} is now {gym.Status}.";
            return RedirectToAction(nameof(Index));
        }

        // POST: /SuperAdmin/DeleteGym/5 — permanently remove a gym and its data
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteGym(int id)
        {
            var gym = await _db.Gyms.FindAsync(id);
            if (gym == null) return NotFound();

            var hasUsers = await _db.Users.AnyAsync(u => u.GymId == id);
            if (hasUsers)
            {
                TempData["Error"] = $"Can't delete {gym.Name} — it still has staff accounts. Suspend it instead, or remove its users first.";
                return RedirectToAction(nameof(Index));
            }

            _db.Gyms.Remove(gym);
            await _db.SaveChangesAsync();

            TempData["Success"] = $"{gym.Name} was permanently deleted.";
            return RedirectToAction(nameof(Index));
        }

        // GET: /SuperAdmin/GymMembers/5 — read-only view into one gym's members.
        public async Task<IActionResult> GymMembers(int id)
        {
            var gym = await _db.Gyms.FindAsync(id);
            if (gym == null) return NotFound();

            ViewData["Title"] = $"{gym.Name} — Members";
            ViewBag.GymName = gym.Name;

            var members = await _db.Members
                .Where(m => m.GymId == id && !m.IsDeleted)
                .OrderByDescending(m => m.JoinedOn)
                .ToListAsync();

            return View(members);
        }

        // GET: /SuperAdmin/ManagePlans — list/add/delete subscription plan templates
        public async Task<IActionResult> ManagePlans()
        {
            ViewData["Title"] = "Manage Subscription Plans";
            var plans = await _db.SubscriptionPlans.OrderBy(p => p.Price).ToListAsync();
            return View(plans);
        }

        // POST: /SuperAdmin/CreatePlan
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreatePlan(SubscriptionPlanConfig model)
        {
            if (!ModelState.IsValid)
            {
                TempData["Error"] = "Please fill in all plan fields correctly.";
                return RedirectToAction(nameof(ManagePlans));
            }

            _db.SubscriptionPlans.Add(model);
            await _db.SaveChangesAsync();

            TempData["Success"] = $"Plan '{model.Name}' created.";
            return RedirectToAction(nameof(ManagePlans));
        }

        // POST: /SuperAdmin/DeletePlan/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeletePlan(int id)
        {
            var plan = await _db.SubscriptionPlans.FindAsync(id);
            if (plan == null) return NotFound();

            _db.SubscriptionPlans.Remove(plan);
            await _db.SaveChangesAsync();

            TempData["Success"] = $"Plan '{plan.Name}' deleted.";
            return RedirectToAction(nameof(ManagePlans));
        }
    }
}
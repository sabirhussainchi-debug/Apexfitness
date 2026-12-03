using ApexFitness.Data;
using ApexFitness.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ApexFitness.Controllers
{
    [Authorize(Roles = "GymOwner,Manager")]
    public class MembershipPlansController : Controller
    {
        private readonly ApplicationDbContext _db;
        private readonly UserManager<ApplicationUser> _userManager;

        public MembershipPlansController(ApplicationDbContext db, UserManager<ApplicationUser> userManager)
        {
            _db = db;
            _userManager = userManager;
        }

        private async Task<int?> GetCurrentGymIdAsync()
        {
            var user = await _userManager.GetUserAsync(User);
            return user?.GymId;
        }

        public async Task<IActionResult> Index()
        {
            ViewData["Title"] = "Membership Plans";
            var gymId = await GetCurrentGymIdAsync();
            if (gymId == null) return Forbid();

            var plans = await _db.MembershipPlans
                .Where(p => p.GymId == gymId)
                .OrderBy(p => p.Price)
                .ToListAsync();

            return View(plans);
        }

        public IActionResult Create()
        {
            ViewData["Title"] = "Add Membership Plan";
            return View(new CreateMembershipPlanViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateMembershipPlanViewModel model)
        {
            ViewData["Title"] = "Add Membership Plan";
            var gymId = await GetCurrentGymIdAsync();
            if (gymId == null) return Forbid();

            if (!ModelState.IsValid) return View(model);

            var plan = new MembershipPlan
            {
                GymId = gymId.Value,
                Name = model.Name,
                DurationMonths = model.DurationMonths,
                Price = model.Price,
                Description = model.Description,
                IsActive = model.IsActive
            };

            _db.MembershipPlans.Add(plan);
            await _db.SaveChangesAsync();

            TempData["Success"] = $"{plan.Name} plan was added.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var gymId = await GetCurrentGymIdAsync();
            if (gymId == null) return Forbid();

            var plan = await _db.MembershipPlans.FirstOrDefaultAsync(p => p.Id == id && p.GymId == gymId);
            if (plan == null) return NotFound();

            _db.MembershipPlans.Remove(plan);
            await _db.SaveChangesAsync();

            TempData["Success"] = $"{plan.Name} plan was removed.";
            return RedirectToAction(nameof(Index));
        }
       
    }
}

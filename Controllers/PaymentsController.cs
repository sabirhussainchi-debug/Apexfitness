using ApexFitness.Data;
using ApexFitness.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ApexFitness.Controllers
{
    [Authorize(Roles = "GymOwner,Manager,Receptionist")]
    public class PaymentsController : Controller
    {
        private readonly ApplicationDbContext _db;
        private readonly UserManager<ApplicationUser> _userManager;

        public PaymentsController(ApplicationDbContext db, UserManager<ApplicationUser> userManager)
        {
            _db = db;
            _userManager = userManager;
        }

        private async Task<int?> GetCurrentGymIdAsync()
        {
            var user = await _userManager.GetUserAsync(User);
            return user?.GymId;
        }

        private static PaymentStatus ComputeStatus(decimal amount, decimal due)
        {
            if (due <= 0) return PaymentStatus.Paid;
            if (amount <= 0) return PaymentStatus.Due;
            return PaymentStatus.Partial;
        }

        [HttpGet]
        public async Task<IActionResult> GetMemberPlanInfo(int memberId)
        {
            var gymId = await GetCurrentGymIdAsync();
            if (gymId == null) return Forbid();

            var member = await _db.Members
                .FirstOrDefaultAsync(m => m.Id == memberId && m.GymId == gymId);

            if (member == null || string.IsNullOrEmpty(member.PlanName))
            {
                return Json(new { success = false });
            }

            // Match the plan by its name within the same gym
            var plan = await _db.MembershipPlans
                .FirstOrDefaultAsync(p => p.GymId == gymId && p.Name == member.PlanName);

            if (plan == null)
            {
                return Json(new { success = false });
            }

            return Json(new
            {
                success = true,
                planId = plan.Id,
                price = plan.Price
            });
        }

        public async Task<IActionResult> Index()
        {
            ViewData["Title"] = "Payments";
            var gymId = await GetCurrentGymIdAsync();
            if (gymId == null) return Forbid();

            var payments = await _db.Payments
                .Include(p => p.Member)
                .Where(p => p.GymId == gymId)
                .OrderByDescending(p => p.PaidOn)
                .ToListAsync();

            return View(payments);
        }

        public async Task<IActionResult> Create()
        {
            ViewData["Title"] = "Record Payment";
            var gymId = await GetCurrentGymIdAsync();
            if (gymId == null) return Forbid();

            var model = new CreatePaymentViewModel
            {
                AvailableMembers = await _db.Members.Where(m => m.GymId == gymId && !m.IsDeleted).OrderBy(m => m.Name).ToListAsync(),
                AvailablePlans = await _db.MembershipPlans.Where(p => p.GymId == gymId && p.IsActive).OrderBy(p => p.Price).ToListAsync()
            };
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreatePaymentViewModel model)
        {
            ViewData["Title"] = "Record Payment";
            var gymId = await GetCurrentGymIdAsync();
            if (gymId == null) return Forbid();

            var member = await _db.Members.FirstOrDefaultAsync(m => m.Id == model.MemberId && m.GymId == gymId);
            if (member == null)
                ModelState.AddModelError(string.Empty, "Select a valid member.");

            MembershipPlan? plan = null;
            if (model.MembershipPlanId != null)
            {
                plan = await _db.MembershipPlans.FirstOrDefaultAsync(p => p.Id == model.MembershipPlanId && p.GymId == gymId);
            }

            if (!ModelState.IsValid)
            {
                model.AvailableMembers = await _db.Members.Where(m => m.GymId == gymId && !m.IsDeleted).OrderBy(m => m.Name).ToListAsync();
                model.AvailablePlans = await _db.MembershipPlans.Where(p => p.GymId == gymId && p.IsActive).OrderBy(p => p.Price).ToListAsync();
                return View(model);
            }

            var payment = new Payment
            {
                GymId = gymId.Value,
                MemberId = member!.Id,
                MembershipPlanName = plan?.Name,
                Discount = model.Discount,
                Amount = model.Amount,
                DueAmount = model.DueAmount,
                Method = model.Method,
                Status = ComputeStatus(model.Amount, model.DueAmount),
                Notes = model.Notes,
                PaidOn = DateTime.UtcNow
            };

            _db.Payments.Add(payment);
            await _db.SaveChangesAsync();

            payment.ReceiptNumber = $"RCP-{payment.Id:D5}";
            await _db.SaveChangesAsync();

            TempData["Success"] = $"Payment {payment.ReceiptNumber} recorded for {member.Name}.";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int id)
        {
            ViewData["Title"] = "Edit Payment";
            var gymId = await GetCurrentGymIdAsync();
            if (gymId == null) return Forbid();

            var payment = await _db.Payments.FirstOrDefaultAsync(p => p.Id == id && p.GymId == gymId);
            if (payment == null) return NotFound();

            var plan = await _db.MembershipPlans.FirstOrDefaultAsync(p => p.GymId == gymId && p.Name == payment.MembershipPlanName);

            var model = new CreatePaymentViewModel
            {
                MemberId = payment.MemberId,
                MembershipPlanId = plan?.Id,
                Discount = payment.Discount,
                Amount = payment.Amount,
                DueAmount = payment.DueAmount,
                Method = payment.Method,
                Notes = payment.Notes,
                ExistingReceiptNumber = payment.ReceiptNumber,
                AvailableMembers = await _db.Members.Where(m => m.GymId == gymId && !m.IsDeleted).OrderBy(m => m.Name).ToListAsync(),
                AvailablePlans = await _db.MembershipPlans.Where(p => p.GymId == gymId && p.IsActive).OrderBy(p => p.Price).ToListAsync()
            };

            ViewBag.PaymentId = payment.Id;
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, CreatePaymentViewModel model)
        {
            ViewData["Title"] = "Edit Payment";
            var gymId = await GetCurrentGymIdAsync();
            if (gymId == null) return Forbid();

            var payment = await _db.Payments.FirstOrDefaultAsync(p => p.Id == id && p.GymId == gymId);
            if (payment == null) return NotFound();

            var member = await _db.Members.FirstOrDefaultAsync(m => m.Id == model.MemberId && m.GymId == gymId);
            if (member == null)
                ModelState.AddModelError(string.Empty, "Select a valid member.");

            MembershipPlan? plan = null;
            if (model.MembershipPlanId != null)
                plan = await _db.MembershipPlans.FirstOrDefaultAsync(p => p.Id == model.MembershipPlanId && p.GymId == gymId);

            if (!ModelState.IsValid)
            {
                model.AvailableMembers = await _db.Members.Where(m => m.GymId == gymId && !m.IsDeleted).OrderBy(m => m.Name).ToListAsync();
                model.AvailablePlans = await _db.MembershipPlans.Where(p => p.GymId == gymId && p.IsActive).OrderBy(p => p.Price).ToListAsync();
                ViewBag.PaymentId = id;
                return View(model);
            }

            payment.MemberId = member!.Id;
            payment.MembershipPlanName = plan?.Name;
            payment.Discount = model.Discount;
            payment.Amount = model.Amount;
            payment.DueAmount = model.DueAmount;
            payment.Method = model.Method;
            payment.Status = ComputeStatus(model.Amount, model.DueAmount);
            payment.Notes = model.Notes;

            await _db.SaveChangesAsync();

            TempData["Success"] = $"Payment {payment.ReceiptNumber} updated.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var gymId = await GetCurrentGymIdAsync();
            if (gymId == null) return Forbid();

            var payment = await _db.Payments.FirstOrDefaultAsync(p => p.Id == id && p.GymId == gymId);
            if (payment == null) return NotFound();

            _db.Payments.Remove(payment);
            await _db.SaveChangesAsync();

            TempData["Success"] = "Payment removed.";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Receipt(int id)
        {
            var gymId = await GetCurrentGymIdAsync();
            if (gymId == null) return Forbid();

            var payment = await _db.Payments
                .Include(p => p.Member)
                .Include(p => p.Gym)
                .FirstOrDefaultAsync(p => p.Id == id && p.GymId == gymId);
            if (payment == null) return NotFound();

            return View(payment);
        }
    }
}
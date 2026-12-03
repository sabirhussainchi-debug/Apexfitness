using ApexFitness.Data;
using ApexFitness.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ApexFitness.Controllers
{
    [Authorize(Roles = "GymOwner,Manager,Receptionist")]
    public class NotificationsController : Controller
    {
        private readonly ApplicationDbContext _db;
        private readonly UserManager<ApplicationUser> _userManager;

        public NotificationsController(ApplicationDbContext db, UserManager<ApplicationUser> userManager)
        {
            _db = db;
            _userManager = userManager;
        }

        private async Task<int?> GetCurrentGymIdAsync()
        {
            var user = await _userManager.GetUserAsync(User);
            return user?.GymId;
        }

        // GET: /Notifications
        public async Task<IActionResult> Index()
        {
            ViewData["Title"] = "Notifications & Reminders";
            var gymId = await GetCurrentGymIdAsync();
            if (gymId == null) return Forbid();

            var today = DateTime.UtcNow.Date;
            var nextWeek = today.AddDays(7);

            // Fetch active members
            var members = await _db.Members
                .Where(m => m.GymId == gymId && !m.IsDeleted)
                .ToListAsync();

            // Expiring soon (using PlanExpiresOn) & Already Expired
            // Expiring soon (e.g., next 7 days) & Already Expired
            var expiringSoon = members.Where(m => m.PlanExpiresOn.HasValue &&
                                                  m.PlanExpiresOn.Value.Date >= today &&
                                                  m.PlanExpiresOn.Value.Date <= nextWeek).ToList();

            var expired = members.Where(m => m.PlanExpiresOn.HasValue &&
                                              m.PlanExpiresOn.Value.Date < today &&
                                              m.Status == MemberStatus.Active).ToList();
            // Fetch payments
            var payments = await _db.Payments
                .Include(p => p.Member)
                .Where(p => p.GymId == gymId)
                .ToListAsync();

            // Filter pending/due payments based on your standard properties (e.g. comparing DueDate or Status if available)
            // If your Payment model uses custom status enums, adjust below as needed:
            var pending = payments.Where(p => p.Status.ToString() == "Pending" || p.Status.ToString() == "Unpaid").ToList();
            var overdue = payments.Where(p => p.Status.ToString() == "Overdue" || (p.Status.ToString() == "Pending" && p.PaidOn.Date < today)).ToList();

            var model = new NotificationsViewModel
            {
                ExpiringSoonMembers = expiringSoon,
                ExpiredMembers = expired,
                PendingPayments = pending,
                OverduePayments = overdue,
                BirthdayTodayMembers = new List<Member>() // Empty list if DateOfBirth isn't tracked in Member model
            };

            return View(model);
        }
    }
}
using ApexFitness.Data;
using ApexFitness.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;

namespace ApexFitness.Controllers
{
    [Authorize(Roles = "GymOwner,Manager,Receptionist")] // Super Admin has its own dashboard
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _db;
        private readonly UserManager<ApplicationUser> _userManager;

        public HomeController(ApplicationDbContext db, UserManager<ApplicationUser> userManager)
        {
            _db = db;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index()
        {
            ViewData["Title"] = "Dashboard";

            var user = await _userManager.GetUserAsync(User);
            if (user?.GymId == null) return Forbid();

            var gymId = user.GymId.Value;

            var members = await _db.Members
                .Where(m => m.GymId == gymId && !m.IsDeleted)
                .OrderByDescending(m => m.JoinedOn)
                .ToListAsync();

            var model = new DashboardViewModel
            {
                TotalMembers = members.Count,
                // Trainers, Payments and Attendance modules aren't built yet —
                // showing 0 instead of a fabricated number until they're real.
                ActiveTrainers = 0,
                MonthlyRevenue = 0,
                TodayCheckIns = 0,
                RecentMembers = members
                    .Take(5)
                    .Select(m => new RecentMemberRow
                    {
                        Name = m.Name,
                        Plan = m.PlanName,
                        JoinedOn = m.JoinedOn,
                        Status = m.Status.ToString()
                    })
                    .ToList()
            };

            return View(model);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
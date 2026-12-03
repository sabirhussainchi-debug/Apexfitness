using ApexFitness.Data;
using ApexFitness.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ApexFitness.Controllers
{
    [Authorize(Roles = "GymOwner,Manager,Receptionist")]
    public class AttendanceController : Controller
    {
        private readonly ApplicationDbContext _db;
        private readonly UserManager<ApplicationUser> _userManager;

        public AttendanceController(ApplicationDbContext db, UserManager<ApplicationUser> userManager)
        {
            _db = db;
            _userManager = userManager;
        }

        private async Task<int?> GetCurrentGymIdAsync()
        {
            var user = await _userManager.GetUserAsync(User);
            return user?.GymId;
        }

        // Shows today's check-ins by default.
        public async Task<IActionResult> Index()
        {
            ViewData["Title"] = "Attendance";
            var gymId = await GetCurrentGymIdAsync();
            if (gymId == null) return Forbid();

            var today = DateTime.UtcNow.Date;
            var records = await _db.Attendances
                .Include(a => a.Member)
                .Where(a => a.GymId == gymId && a.CheckInTime.Date == today)
                .OrderByDescending(a => a.CheckInTime)
                .ToListAsync();

            return View(records);
        }

        // GET: /Attendance/CheckIn — simple form to check a member in
        public async Task<IActionResult> CheckIn()
        {
            ViewData["Title"] = "Check In Member";
            var gymId = await GetCurrentGymIdAsync();
            if (gymId == null) return Forbid();

            var model = new CreateAttendanceViewModel
            {
                AvailableMembers = await _db.Members.Where(m => m.GymId == gymId && !m.IsDeleted).OrderBy(m => m.Name).ToListAsync()
            };
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CheckIn(CreateAttendanceViewModel model)
        {
            ViewData["Title"] = "Check In Member";
            var gymId = await GetCurrentGymIdAsync();
            if (gymId == null) return Forbid();

            // Guard: the selected member must actually belong to this gym.
            var member = await _db.Members.FirstOrDefaultAsync(m => m.Id == model.MemberId && m.GymId == gymId);
            if (member == null)
            {
                ModelState.AddModelError(string.Empty, "Select a valid member.");
                model.AvailableMembers = await _db.Members.Where(m => m.GymId == gymId && !m.IsDeleted).OrderBy(m => m.Name).ToListAsync();
                return View(model);
            }

            _db.Attendances.Add(new Attendance
            {
                GymId = gymId.Value,
                MemberId = member.Id,
                CheckInTime = DateTime.UtcNow
            });
            await _db.SaveChangesAsync();

            TempData["Success"] = $"{member.Name} checked in.";
            return RedirectToAction(nameof(Index));
        }

        // POST: /Attendance/CheckOut/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CheckOut(int id)
        {
            var gymId = await GetCurrentGymIdAsync();
            if (gymId == null) return Forbid();

            var record = await _db.Attendances.FirstOrDefaultAsync(a => a.Id == id && a.GymId == gymId);
            if (record == null) return NotFound();

            record.CheckOutTime = DateTime.UtcNow;
            await _db.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        // GET: /Attendance/FaceCheckIn — webcam-based face recognition check-in
        public async Task<IActionResult> FaceCheckIn()
        {
            ViewData["Title"] = "Face Check-In";
            var gymId = await GetCurrentGymIdAsync();
            if (gymId == null) return Forbid();

            var members = await _db.Members
                .Where(m => m.GymId == gymId && !m.IsDeleted && m.FaceDescriptor != null)
                .Select(m => new { m.Id, m.Name, m.FaceDescriptor })
                .ToListAsync();

            ViewBag.MembersJson = System.Text.Json.JsonSerializer.Serialize(members,
    new System.Text.Json.JsonSerializerOptions { PropertyNamingPolicy = System.Text.Json.JsonNamingPolicy.CamelCase });
            ViewBag.RegisteredCount = members.Count;

            return View();
        }

        // POST: /Attendance/FaceCheckInSubmit — called via fetch() once a match is found client-side
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> FaceCheckInSubmit(int memberId)
        {
            var gymId = await GetCurrentGymIdAsync();
            if (gymId == null) return Forbid();

            var member = await _db.Members.FirstOrDefaultAsync(m => m.Id == memberId && m.GymId == gymId && !m.IsDeleted);
            if (member == null) return Json(new { success = false, message = "Member not found." });

            var alreadyCheckedInToday = await _db.Attendances.AnyAsync(a =>
                a.GymId == gymId && a.MemberId == memberId && a.CheckInTime.Date == DateTime.UtcNow.Date);

            if (alreadyCheckedInToday)
                return Json(new { success = false, message = $"{member.Name} is already checked in today." });

            _db.Attendances.Add(new Attendance
            {
                GymId = gymId.Value,
                MemberId = member.Id,
                CheckInTime = DateTime.UtcNow
            });
            await _db.SaveChangesAsync();

            return Json(new { success = true, name = member.Name });
        }
    }
}
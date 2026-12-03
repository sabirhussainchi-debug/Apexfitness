using ApexFitness.Data;
using ApexFitness.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace ApexFitness.Controllers
{
    [Authorize(Roles = "GymOwner,Manager,Receptionist")]
    public class MembersController : Controller
    {
        private readonly ApplicationDbContext _db;
        private readonly UserManager<ApplicationUser> _userManager;

        public MembersController(ApplicationDbContext db, UserManager<ApplicationUser> userManager)
        {
            _db = db;
            _userManager = userManager;
        }

        private async Task<int?> GetCurrentGymIdAsync()
        {
            var user = await _userManager.GetUserAsync(User);
            return user?.GymId;
        }

        private async Task LoadPlansSelectListAsync(int gymId, string? selectedPlan = null)
        {
            var plans = await _db.MembershipPlans
                .Where(p => p.GymId == gymId && p.IsActive)
                .OrderBy(p => p.Price)
                .ToListAsync();

            ViewBag.MembershipPlans = new SelectList(plans, "Name", "Name", selectedPlan);
        }

        public async Task<IActionResult> Index()
        {
            ViewData["Title"] = "Members";
            var gymId = await GetCurrentGymIdAsync();
            if (gymId == null) return Forbid();

            var members = await _db.Members
                .Where(m => m.GymId == gymId && !m.IsDeleted)
                .OrderByDescending(m => m.JoinedOn)
                .ToListAsync();

            return View(members);
        }

        public async Task<IActionResult> Create()
        {
            ViewData["Title"] = "Add Member";
            var gymId = await GetCurrentGymIdAsync();
            if (gymId == null) return Forbid();

            await LoadPlansSelectListAsync(gymId.Value);
            return View(new CreateMemberViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateMemberViewModel model)
        {
            ViewData["Title"] = "Add Member";
            var gymId = await GetCurrentGymIdAsync();
            if (gymId == null) return Forbid();

            if (!ModelState.IsValid)
            {
                await LoadPlansSelectListAsync(gymId.Value, model.PlanName);
                return View(model);
            }

            var member = new Member
            {
                GymId = gymId.Value,
                Name = model.Name,
                Email = model.Email,
                Phone = model.Phone,
                PlanName = model.PlanName,
                PlanExpiresOn = model.PlanExpiresOn,
                Status = model.Status,
                JoinedOn = DateTime.UtcNow
            };

            _db.Members.Add(member);
            await _db.SaveChangesAsync();

            TempData["Success"] = $"{member.Name} was added.";
            return RedirectToAction(nameof(Index));
        }

        // GET: /Members/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            ViewData["Title"] = "Edit Member";
            var gymId = await GetCurrentGymIdAsync();
            if (gymId == null) return Forbid();

            var member = await _db.Members.FirstOrDefaultAsync(m => m.Id == id && m.GymId == gymId);
            if (member == null) return NotFound();

            var model = new CreateMemberViewModel
            {
                Name = member.Name,
                Email = member.Email,
                Phone = member.Phone,
                PlanName = member.PlanName,
                PlanExpiresOn = member.PlanExpiresOn,
                Status = member.Status
            };

            await LoadPlansSelectListAsync(gymId.Value, member.PlanName);
            ViewBag.MemberId = member.Id;
            return View(model);
        }

        // POST: /Members/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, CreateMemberViewModel model)
        {
            ViewData["Title"] = "Edit Member";
            var gymId = await GetCurrentGymIdAsync();
            if (gymId == null) return Forbid();

            var member = await _db.Members.FirstOrDefaultAsync(m => m.Id == id && m.GymId == gymId);
            if (member == null) return NotFound();

            if (!ModelState.IsValid)
            {
                await LoadPlansSelectListAsync(gymId.Value, model.PlanName);
                ViewBag.MemberId = id;
                return View(model);
            }

            member.Name = model.Name;
            member.Email = model.Email;
            member.Phone = model.Phone;
            member.PlanName = model.PlanName;
            member.PlanExpiresOn = model.PlanExpiresOn;
            member.Status = model.Status;

            await _db.SaveChangesAsync();

            TempData["Success"] = $"{member.Name} was updated.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var gymId = await GetCurrentGymIdAsync();
            if (gymId == null) return Forbid();

            var member = await _db.Members.FirstOrDefaultAsync(m => m.Id == id && m.GymId == gymId);
            if (member == null) return NotFound();

            member.IsDeleted = true;
            await _db.SaveChangesAsync();

            TempData["Success"] = $"{member.Name} was removed.";
            return RedirectToAction(nameof(Index));
        }

        // GET: /Members/RegisterFace/5
        public async Task<IActionResult> RegisterFace(int id)
        {
            var gymId = await GetCurrentGymIdAsync();
            if (gymId == null) return Forbid();

            var member = await _db.Members.FirstOrDefaultAsync(m => m.Id == id && m.GymId == gymId && !m.IsDeleted);
            if (member == null) return NotFound();

            ViewData["Title"] = $"Register Face — {member.Name}";
            ViewBag.MemberId = member.Id;
            ViewBag.MemberName = member.Name;
            ViewBag.AlreadyRegistered = !string.IsNullOrEmpty(member.FaceDescriptor);

            return View();
        }

        // POST: /Members/SaveFaceDescriptor — called via fetch() from the webcam capture page
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SaveFaceDescriptor(int memberId, string descriptor)
        {
            var gymId = await GetCurrentGymIdAsync();
            if (gymId == null) return Forbid();

            var member = await _db.Members.FirstOrDefaultAsync(m => m.Id == memberId && m.GymId == gymId && !m.IsDeleted);
            if (member == null) return NotFound();

            member.FaceDescriptor = descriptor;
            await _db.SaveChangesAsync();

            return Json(new { success = true });
        }
    }
}
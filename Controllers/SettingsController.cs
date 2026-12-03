using ApexFitness.Data;
using ApexFitness.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace ApexFitness.Controllers
{
    [Authorize]
    public class SettingsController : Controller
    {
        private readonly ApplicationDbContext _db;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;

        public SettingsController(ApplicationDbContext db, UserManager<ApplicationUser> userManager, SignInManager<ApplicationUser> signInManager)
        {
            _db = db;
            _userManager = userManager;
            _signInManager = signInManager;
        }

        // GET: /Settings — index/hub page
        public IActionResult Index()
        {
            ViewData["Title"] = "Settings Hub";
            return View();
        }

        // ===== 1. Profile Settings =====
        public async Task<IActionResult> Profile()
        {
            ViewData["Title"] = "Profile Settings";
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return NotFound();

            var model = new ProfileSettingsViewModel
            {
                FullName = user.FullName ?? string.Empty,
                Email = user.Email ?? string.Empty,
                Phone = user.PhoneNumber
            };
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Profile(ProfileSettingsViewModel model)
        {
            ViewData["Title"] = "Profile Settings";
            if (!ModelState.IsValid) return View(model);

            var user = await _userManager.GetUserAsync(User);
            if (user == null) return NotFound();

            user.FullName = model.FullName;
            user.PhoneNumber = model.Phone;

            var result = await _userManager.UpdateAsync(user);
            if (!result.Succeeded)
            {
                foreach (var err in result.Errors) ModelState.AddModelError(string.Empty, err.Description);
                return View(model);
            }

            TempData["Success"] = "Profile updated successfully.";
            return RedirectToAction(nameof(Profile));
        }

        // ===== 2. Change Password =====
        public IActionResult ChangePassword()
        {
            ViewData["Title"] = "Change Password";
            return View(new ChangePasswordViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ChangePassword(ChangePasswordViewModel model)
        {
            ViewData["Title"] = "Change Password";
            if (!ModelState.IsValid) return View(model);

            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Forbid();

            var result = await _userManager.ChangePasswordAsync(user, model.CurrentPassword, model.NewPassword);
            if (!result.Succeeded)
            {
                foreach (var error in result.Errors)
                    ModelState.AddModelError(string.Empty, error.Description);
                return View(model);
            }

            await _signInManager.RefreshSignInAsync(user);
            TempData["Success"] = "Password changed successfully.";
            return RedirectToAction(nameof(Index));
        }

        // ===== 3. System Settings (Gym-wide configuration) =====
        [Authorize(Roles = "GymOwner,Manager")]
        public async Task<IActionResult> System()
        {
            ViewData["Title"] = "System Settings";
            var user = await _userManager.GetUserAsync(User);
            if (user?.GymId == null) return Forbid();

            var gym = await _db.Gyms.FindAsync(user.GymId.Value);
            if (gym == null) return NotFound();

            var model = new SystemSettingsViewModel
            {
                GymName = gym.Name,
                Address = gym.Address,
                City = gym.City,
                Country = gym.Country,
                Phone = gym.Phone
            };
            return View(model);
        }

        [HttpPost, Authorize(Roles = "GymOwner,Manager")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> System(SystemSettingsViewModel model)
        {
            ViewData["Title"] = "System Settings";
            if (!ModelState.IsValid) return View(model);

            var user = await _userManager.GetUserAsync(User);
            if (user?.GymId == null) return Forbid();

            var gym = await _db.Gyms.FindAsync(user.GymId.Value);
            if (gym == null) return NotFound();

            gym.Name = model.GymName;
            gym.Address = model.Address;
            gym.City = model.City;
            gym.Country = model.Country;
            gym.Phone = model.Phone;

            await _db.SaveChangesAsync();
            TempData["Success"] = "Gym system settings updated successfully.";
            return RedirectToAction(nameof(System));
        }
    }
}
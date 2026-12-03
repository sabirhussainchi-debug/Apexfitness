using ApexFitness.Data;
using ApexFitness.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ApexFitness.Controllers
{
    [Authorize(Roles = "GymOwner,Manager")]
    public class ClassesController : Controller
    {
        private readonly ApplicationDbContext _db;
        private readonly UserManager<ApplicationUser> _userManager;

        public ClassesController(ApplicationDbContext db, UserManager<ApplicationUser> userManager)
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
            ViewData["Title"] = "Classes / Schedule";
            var gymId = await GetCurrentGymIdAsync();
            if (gymId == null) return Forbid();

            var classes = await _db.GymClasses
                .Include(c => c.Trainer)
                .Where(c => c.GymId == gymId)
                .OrderBy(c => c.DayOfWeek).ThenBy(c => c.StartTime)
                .ToListAsync();

            return View(classes);
        }

        public async Task<IActionResult> Create()
        {
            ViewData["Title"] = "Add Class";
            var gymId = await GetCurrentGymIdAsync();
            if (gymId == null) return Forbid();

            var model = new CreateClassViewModel
            {
                AvailableTrainers = await _db.Trainers.Where(t => t.GymId == gymId).OrderBy(t => t.Name).ToListAsync()
            };
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateClassViewModel model)
        {
            ViewData["Title"] = "Add Class";
            var gymId = await GetCurrentGymIdAsync();
            if (gymId == null) return Forbid();

            if (!ModelState.IsValid)
            {
                model.AvailableTrainers = await _db.Trainers.Where(t => t.GymId == gymId).OrderBy(t => t.Name).ToListAsync();
                return View(model);
            }

            // Guard against assigning a trainer from a DIFFERENT gym via a crafted request.
            if (model.TrainerId != null)
            {
                var trainerBelongsToGym = await _db.Trainers.AnyAsync(t => t.Id == model.TrainerId && t.GymId == gymId);
                if (!trainerBelongsToGym) model.TrainerId = null;
            }

            var gymClass = new GymClass
            {
                GymId = gymId.Value,
                Name = model.Name,
                TrainerId = model.TrainerId,
                DayOfWeek = model.DayOfWeek,
                StartTime = model.StartTime,
                Capacity = model.Capacity
            };

            _db.GymClasses.Add(gymClass);
            await _db.SaveChangesAsync();

            TempData["Success"] = $"{gymClass.Name} class was added.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var gymId = await GetCurrentGymIdAsync();
            if (gymId == null) return Forbid();

            var gymClass = await _db.GymClasses.FirstOrDefaultAsync(c => c.Id == id && c.GymId == gymId);
            if (gymClass == null) return NotFound();

            _db.GymClasses.Remove(gymClass);
            await _db.SaveChangesAsync();

            TempData["Success"] = $"{gymClass.Name} class was removed.";
            return RedirectToAction(nameof(Index));
        }
        
    }
}

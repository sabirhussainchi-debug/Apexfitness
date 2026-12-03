using ApexFitness.Data;
using ApexFitness.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ApexFitness.Controllers
{
    [Authorize(Roles = "GymOwner,Manager")]
    public class TrainersController : Controller
    {
        private readonly ApplicationDbContext _db;
        private readonly UserManager<ApplicationUser> _userManager;

        public TrainersController(ApplicationDbContext db, UserManager<ApplicationUser> userManager)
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
            ViewData["Title"] = "Trainers";
            var gymId = await GetCurrentGymIdAsync();
            if (gymId == null) return Forbid();

            var trainers = await _db.Trainers
                .Where(t => t.GymId == gymId)
                .OrderByDescending(t => t.JoinedOn)
                .ToListAsync();

            return View(trainers);
        }

        public IActionResult Create()
        {
            ViewData["Title"] = "Add Trainer";
            return View(new CreateTrainerViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateTrainerViewModel model)
        {
            ViewData["Title"] = "Add Trainer";
            var gymId = await GetCurrentGymIdAsync();
            if (gymId == null) return Forbid();

            if (!ModelState.IsValid) return View(model);

            var trainer = new Trainer
            {
                GymId = gymId.Value,
                Name = model.Name,
                Email = model.Email,
                Phone = model.Phone,
                Specialization = model.Specialization,
                Status = model.Status,
                JoinedOn = DateTime.UtcNow
            };

            _db.Trainers.Add(trainer);
            await _db.SaveChangesAsync();

            TempData["Success"] = $"{trainer.Name} was added.";
            return RedirectToAction(nameof(Index));
        }

        // GET: /Trainers/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            ViewData["Title"] = "Edit Trainer";
            var gymId = await GetCurrentGymIdAsync();
            if (gymId == null) return Forbid();

            var trainer = await _db.Trainers.FirstOrDefaultAsync(t => t.Id == id && t.GymId == gymId);
            if (trainer == null) return NotFound();

            var model = new CreateTrainerViewModel
            {
                Name = trainer.Name,
                Email = trainer.Email,
                Phone = trainer.Phone,
                Specialization = trainer.Specialization,
                Status = trainer.Status
            };

            ViewBag.TrainerId = trainer.Id;
            return View(model);
        }

        // POST: /Trainers/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, CreateTrainerViewModel model)
        {
            ViewData["Title"] = "Edit Trainer";
            var gymId = await GetCurrentGymIdAsync();
            if (gymId == null) return Forbid();

            var trainer = await _db.Trainers.FirstOrDefaultAsync(t => t.Id == id && t.GymId == gymId);
            if (trainer == null) return NotFound();

            if (!ModelState.IsValid)
            {
                ViewBag.TrainerId = id;
                return View(model);
            }

            trainer.Name = model.Name;
            trainer.Email = model.Email;
            trainer.Phone = model.Phone;
            trainer.Specialization = model.Specialization;
            trainer.Status = model.Status;

            await _db.SaveChangesAsync();

            TempData["Success"] = $"{trainer.Name} was updated.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var gymId = await GetCurrentGymIdAsync();
            if (gymId == null) return Forbid();

            var trainer = await _db.Trainers.FirstOrDefaultAsync(t => t.Id == id && t.GymId == gymId);
            if (trainer == null) return NotFound();

            _db.Trainers.Remove(trainer);
            await _db.SaveChangesAsync();

            TempData["Success"] = $"{trainer.Name} was removed.";
            return RedirectToAction(nameof(Index));
        }
    }
}

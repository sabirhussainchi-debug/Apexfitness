using ApexFitness.Data;
using ApexFitness.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ApexFitness.Controllers
{
    public class ExpensesController : Controller
    {
        private readonly ApplicationDbContext _db;
        private readonly UserManager<ApplicationUser> _userManager;

        public ExpensesController(ApplicationDbContext db, UserManager<ApplicationUser> userManager)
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
            ViewData["Title"] = "Expenses";
            var gymId = await GetCurrentGymIdAsync();
            if (gymId == null) return Forbid();

            var expenses = await _db.Expenses
                .Where(e => e.GymId == gymId)
                .OrderByDescending(e => e.SpentOn)
                .ToListAsync();

            return View(expenses);
        }

        public IActionResult Create()
        {
            ViewData["Title"] = "Add Expense";
            return View(new CreateExpenseViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateExpenseViewModel model)
        {
            ViewData["Title"] = "Add Expense";
            var gymId = await GetCurrentGymIdAsync();
            if (gymId == null) return Forbid();

            if (!ModelState.IsValid) return View(model);

            _db.Expenses.Add(new Expense
            {
                GymId = gymId.Value,
                Category = model.Category,
                Amount = model.Amount,
                SpentOn = model.SpentOn,
                Notes = model.Notes
            });
            await _db.SaveChangesAsync();

            TempData["Success"] = "Expense recorded.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var gymId = await GetCurrentGymIdAsync();
            if (gymId == null) return Forbid();

            var expense = await _db.Expenses.FirstOrDefaultAsync(e => e.Id == id && e.GymId == gymId);
            if (expense == null) return NotFound();

            _db.Expenses.Remove(expense);
            await _db.SaveChangesAsync();

            TempData["Success"] = "Expense removed.";
            return RedirectToAction(nameof(Index));
        }
    }
}

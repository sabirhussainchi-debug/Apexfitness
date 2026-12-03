using ApexFitness.Data;
using ApexFitness.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ApexFitness.Controllers
{
    [Authorize(Roles = "GymOwner,Manager,Receptionist")]
    public class CafeController : Controller
    {
        private readonly ApplicationDbContext _db;
        private readonly UserManager<ApplicationUser> _userManager;

        public CafeController(ApplicationDbContext db, UserManager<ApplicationUser> userManager)
        {
            _db = db;
            _userManager = userManager;
        }

        private async Task<int?> GetCurrentGymIdAsync()
        {
            var user = await _userManager.GetUserAsync(User);
            return user?.GymId;
        }

        // ===== Inventory =====

        public async Task<IActionResult> Index()
        {
            ViewData["Title"] = "Cafe & Bar";
            var gymId = await GetCurrentGymIdAsync();
            if (gymId == null) return Forbid();

            var items = await _db.CafeItems
                .Where(c => c.GymId == gymId.Value)
                .OrderBy(c => c.Category)
                .ThenBy(c => c.Name)
                .ToListAsync();

            return View(items);
        }

        public IActionResult Create()
        {
            ViewData["Title"] = "Add Cafe Item";
            return View(new CreateCafeItemViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateCafeItemViewModel model)
        {
            ViewData["Title"] = "Add Cafe Item";
            var gymId = await GetCurrentGymIdAsync();
            if (gymId == null) return Forbid();

            if (!ModelState.IsValid) return View(model);

            _db.CafeItems.Add(new CafeItem
            {
                GymId = gymId.Value,
                Name = model.Name,
                Category = model.Category,
                Price = model.Price,
                StockQuantity = model.StockQuantity,
                IsAvailable = model.IsAvailable
            });
            await _db.SaveChangesAsync();

            TempData["Success"] = "Cafe item added.";
            return RedirectToAction(nameof(Index));
        }

        // GET: /Cafe/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            ViewData["Title"] = "Edit Cafe Item";
            var gymId = await GetCurrentGymIdAsync();
            if (gymId == null) return Forbid();

            var item = await _db.CafeItems.FirstOrDefaultAsync(c => c.Id == id && c.GymId == gymId);
            if (item == null) return NotFound();

            var model = new CreateCafeItemViewModel
            {
                Name = item.Name,
                Category = item.Category,
                Price = item.Price,
                StockQuantity = item.StockQuantity,
                IsAvailable = item.IsAvailable
            };

            ViewBag.ItemId = item.Id;
            return View(model);
        }

        // POST: /Cafe/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, CreateCafeItemViewModel model)
        {
            ViewData["Title"] = "Edit Cafe Item";
            var gymId = await GetCurrentGymIdAsync();
            if (gymId == null) return Forbid();

            var item = await _db.CafeItems.FirstOrDefaultAsync(c => c.Id == id && c.GymId == gymId);
            if (item == null) return NotFound();

            if (!ModelState.IsValid)
            {
                ViewBag.ItemId = id;
                return View(model);
            }

            item.Name = model.Name;
            item.Category = model.Category;
            item.Price = model.Price;
            item.StockQuantity = model.StockQuantity;
            item.IsAvailable = model.IsAvailable;

            await _db.SaveChangesAsync();

            TempData["Success"] = $"{item.Name} was updated.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var gymId = await GetCurrentGymIdAsync();
            if (gymId == null) return Forbid();

            var item = await _db.CafeItems.FirstOrDefaultAsync(c => c.Id == id && c.GymId == gymId);
            if (item == null) return NotFound();

            _db.CafeItems.Remove(item);
            await _db.SaveChangesAsync();

            TempData["Success"] = $"{item.Name} was removed.";
            return RedirectToAction(nameof(Index));
        }

        // ===== Selling / issuing an item to a Member or Trainer =====

        // GET: /Cafe/Sell
        public async Task<IActionResult> Sell()
        {
            ViewData["Title"] = "Sell / Issue Item";
            var gymId = await GetCurrentGymIdAsync();
            if (gymId == null) return Forbid();

            var model = new CreateCafeSaleViewModel
            {
                AvailableMembers = await _db.Members.Where(m => m.GymId == gymId && !m.IsDeleted).OrderBy(m => m.Name).ToListAsync(),
                AvailableTrainers = await _db.Trainers.Where(t => t.GymId == gymId).OrderBy(t => t.Name).ToListAsync(),
                AvailableItems = await _db.CafeItems
                    .Where(c => c.GymId == gymId && c.IsAvailable && c.StockQuantity > 0)
                    .OrderBy(c => c.Name)
                    .ToListAsync()
            };
            return View(model);
        }

        // POST: /Cafe/Sell
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Sell(CreateCafeSaleViewModel model)
        {
            ViewData["Title"] = "Sell / Issue Item";
            var gymId = await GetCurrentGymIdAsync();
            if (gymId == null) return Forbid();

            var item = await _db.CafeItems.FirstOrDefaultAsync(c => c.Id == model.CafeItemId && c.GymId == gymId);
            if (item == null)
                ModelState.AddModelError(string.Empty, "Select a valid item.");
            else if (item.StockQuantity < model.Quantity)
                ModelState.AddModelError(string.Empty, $"Only {item.StockQuantity} in stock — reduce the quantity.");

            Member? member = null;
            Trainer? trainer = null;

            if (model.Recipient == RecipientType.Member)
            {
                member = await _db.Members.FirstOrDefaultAsync(m => m.Id == model.MemberId && m.GymId == gymId);
                if (member == null) ModelState.AddModelError(string.Empty, "Select a valid member.");
            }
            else
            {
                trainer = await _db.Trainers.FirstOrDefaultAsync(t => t.Id == model.TrainerId && t.GymId == gymId);
                if (trainer == null) ModelState.AddModelError(string.Empty, "Select a valid trainer.");
            }

            if (!ModelState.IsValid)
            {
                model.AvailableMembers = await _db.Members.Where(m => m.GymId == gymId && !m.IsDeleted).OrderBy(m => m.Name).ToListAsync();
                model.AvailableTrainers = await _db.Trainers.Where(t => t.GymId == gymId).OrderBy(t => t.Name).ToListAsync();
                model.AvailableItems = await _db.CafeItems.Where(c => c.GymId == gymId && c.IsAvailable && c.StockQuantity > 0).OrderBy(c => c.Name).ToListAsync();
                return View(model);
            }

            // Deduct stock and record the sale together — keeps inventory accurate.
            item!.StockQuantity -= model.Quantity;

            var sale = new CafeSale
            {
                GymId = gymId.Value,
                CafeItemId = item.Id,
                Recipient = model.Recipient,
                MemberId = member?.Id,
                TrainerId = trainer?.Id,
                Quantity = model.Quantity,
                TotalAmount = item.Price * model.Quantity,
                SoldOn = DateTime.UtcNow
            };

            _db.CafeSales.Add(sale);
            await _db.SaveChangesAsync();

            var recipientName = member?.Name ?? trainer?.Name ?? "someone";
            TempData["Success"] = $"{model.Quantity} x {item.Name} given to {recipientName} — Rs {sale.TotalAmount:N0}.";
            return RedirectToAction(nameof(Sales));
        }

        // GET: /Cafe/Sales — history of items given out
        public async Task<IActionResult> Sales()
        {
            ViewData["Title"] = "Cafe Sales History";
            var gymId = await GetCurrentGymIdAsync();
            if (gymId == null) return Forbid();

            var sales = await _db.CafeSales
                .Include(s => s.CafeItem)
                .Include(s => s.Member)
                .Include(s => s.Trainer)
                .Where(s => s.GymId == gymId)
                .OrderByDescending(s => s.SoldOn)
                .ToListAsync();

            return View(sales);
        }
    }
}
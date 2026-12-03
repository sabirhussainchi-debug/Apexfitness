using ApexFitness.Data;
using ApexFitness.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ApexFitness.Controllers
{
    [Authorize(Roles = "GymOwner,Manager,Receptionist")]
    public class ReportsController : Controller
    {
        private readonly ApplicationDbContext _db;
        private readonly UserManager<ApplicationUser> _userManager;

        public ReportsController(ApplicationDbContext db, UserManager<ApplicationUser> userManager)
        {
            _db = db;
            _userManager = userManager;
        }

        private async Task<int?> GetCurrentGymIdAsync()
        {
            var user = await _userManager.GetUserAsync(User);
            return user?.GymId;
        }

        // GET: /Reports — hub page, one card per report
        public IActionResult Index()
        {
            ViewData["Title"] = "Reports";
            return View();
        }

        // ===== 1. Member Report =====
        public async Task<IActionResult> Members(DateTime? dateFrom, DateTime? dateTo, string? status, string? q)
        {
            ViewData["Title"] = "Member Report";
            var gymId = await GetCurrentGymIdAsync();
            if (gymId == null) return Forbid();

            var query = _db.Members.Where(m => m.GymId == gymId && !m.IsDeleted);
            if (dateFrom.HasValue) query = query.Where(m => m.JoinedOn.Date >= dateFrom.Value.Date);
            if (dateTo.HasValue) query = query.Where(m => m.JoinedOn.Date <= dateTo.Value.Date);
            if (!string.IsNullOrEmpty(status)) query = query.Where(m => m.Status.ToString() == status);
            if (!string.IsNullOrEmpty(q)) query = query.Where(m => m.Name.Contains(q) || (m.Phone != null && m.Phone.Contains(q)));

            var model = new MemberReportViewModel
            {
                DateFrom = dateFrom,
                DateTo = dateTo,
                Status = status,
                Query = q,
                Results = await query.OrderByDescending(m => m.JoinedOn).ToListAsync()
            };
            return View(model);
        }

        // ===== 2. Payment & Revenue Report =====
        public async Task<IActionResult> Payments(DateTime? dateFrom, DateTime? dateTo, string? method, string? status, string? q)
        {
            ViewData["Title"] = "Payment & Revenue Report";
            var gymId = await GetCurrentGymIdAsync();
            if (gymId == null) return Forbid();

            var query = _db.Payments.Include(p => p.Member).Where(p => p.GymId == gymId);
            if (dateFrom.HasValue) query = query.Where(p => p.PaidOn.Date >= dateFrom.Value.Date);
            if (dateTo.HasValue) query = query.Where(p => p.PaidOn.Date <= dateTo.Value.Date);
            if (!string.IsNullOrEmpty(method)) query = query.Where(p => p.Method == method);
            if (!string.IsNullOrEmpty(status)) query = query.Where(p => p.Status.ToString() == status);
            if (!string.IsNullOrEmpty(q)) query = query.Where(p => p.Member != null && p.Member.Name.Contains(q));

            var results = await query.OrderByDescending(p => p.PaidOn).ToListAsync();

            var model = new PaymentReportViewModel
            {
                DateFrom = dateFrom,
                DateTo = dateTo,
                Method = method,
                Status = status,
                Query = q,
                Results = results,
                TotalPaid = results.Sum(p => p.Amount),
                TotalDue = results.Sum(p => p.DueAmount)
            };
            return View(model);
        }

        // ===== 3. Attendance Report =====
        public async Task<IActionResult> Attendance(DateTime? dateFrom, DateTime? dateTo, string? q)
        {
            ViewData["Title"] = "Attendance Report";
            var gymId = await GetCurrentGymIdAsync();
            if (gymId == null) return Forbid();

            var query = _db.Attendances.Include(a => a.Member).Where(a => a.GymId == gymId);
            if (dateFrom.HasValue) query = query.Where(a => a.CheckInTime.Date >= dateFrom.Value.Date);
            if (dateTo.HasValue) query = query.Where(a => a.CheckInTime.Date <= dateTo.Value.Date);
            if (!string.IsNullOrEmpty(q)) query = query.Where(a => a.Member != null && a.Member.Name.Contains(q));

            var model = new AttendanceReportViewModel
            {
                DateFrom = dateFrom,
                DateTo = dateTo,
                Query = q,
                Results = await query.OrderByDescending(a => a.CheckInTime).ToListAsync()
            };
            return View(model);
        }

        // ===== 4. Trainer Report =====
        public async Task<IActionResult> Trainers(string? status, string? q)
        {
            ViewData["Title"] = "Trainer Report";
            var gymId = await GetCurrentGymIdAsync();
            if (gymId == null) return Forbid();

            var query = _db.Trainers.Where(t => t.GymId == gymId);
            if (!string.IsNullOrEmpty(status)) query = query.Where(t => t.Status.ToString() == status);
            if (!string.IsNullOrEmpty(q)) query = query.Where(t => t.Name.Contains(q) || (t.Phone != null && t.Phone.Contains(q)));

            var model = new TrainerReportViewModel
            {
                Status = status,
                Query = q,
                Results = await query.OrderBy(t => t.Name).ToListAsync()
            };
            return View(model);
        }

        // ===== 5. Membership Report (per-plan breakdown) =====
        public async Task<IActionResult> Membership()
        {
            ViewData["Title"] = "Membership Report";
            var gymId = await GetCurrentGymIdAsync();
            if (gymId == null) return Forbid();

            var members = await _db.Members.Where(m => m.GymId == gymId && !m.IsDeleted).ToListAsync();
            var payments = await _db.Payments.Where(p => p.GymId == gymId).ToListAsync();

            var rows = members
                .GroupBy(m => m.PlanName)
                .Select(g => new MembershipReportRow
                {
                    PlanName = g.Key,
                    MemberCount = g.Count(),
                    TotalRevenue = payments.Where(p => p.MembershipPlanName == g.Key).Sum(p => p.Amount)
                })
                .OrderByDescending(r => r.MemberCount)
                .ToList();

            return View(new MembershipReportViewModel { Results = rows });
        }

        // ===== 6. Expense Report =====
        public async Task<IActionResult> Expenses(DateTime? dateFrom, DateTime? dateTo, string? category)
        {
            ViewData["Title"] = "Expense Report";
            var gymId = await GetCurrentGymIdAsync();
            if (gymId == null) return Forbid();

            var query = _db.Expenses.Where(e => e.GymId == gymId);
            if (dateFrom.HasValue) query = query.Where(e => e.SpentOn.Date >= dateFrom.Value.Date);
            if (dateTo.HasValue) query = query.Where(e => e.SpentOn.Date <= dateTo.Value.Date);
            if (!string.IsNullOrEmpty(category)) query = query.Where(e => e.Category == category);

            var results = await query.OrderByDescending(e => e.SpentOn).ToListAsync();

            var model = new ExpenseReportViewModel
            {
                DateFrom = dateFrom,
                DateTo = dateTo,
                Category = category,
                Results = results,
                Total = results.Sum(e => e.Amount)
            };
            return View(model);
        }

        // ===== 7. Profit & Loss Report =====
        public async Task<IActionResult> ProfitLoss(DateTime? dateFrom, DateTime? dateTo)
        {
            ViewData["Title"] = "Profit & Loss Report";
            var gymId = await GetCurrentGymIdAsync();
            if (gymId == null) return Forbid();

            var from = dateFrom ?? DateTime.UtcNow.AddMonths(-1);
            var to = dateTo ?? DateTime.UtcNow;

            var revenueLines = await _db.Payments
                .Include(p => p.Member)
                .Where(p => p.GymId == gymId && p.PaidOn.Date >= from.Date && p.PaidOn.Date <= to.Date)
                .OrderByDescending(p => p.PaidOn)
                .ToListAsync();

            var expenseLines = await _db.Expenses
                .Where(e => e.GymId == gymId && e.SpentOn.Date >= from.Date && e.SpentOn.Date <= to.Date)
                .OrderByDescending(e => e.SpentOn)
                .ToListAsync();

            // Revenue grouped by payment method, expenses grouped by category —
            // mirrors the "Income Table" / "Expense Table" breakdown style.
            var revenueByMethod = revenueLines
                .GroupBy(p => p.Method)
                .Select(g => new CategoryAmount { Label = g.Key, Amount = g.Sum(p => p.Amount) })
                .OrderByDescending(c => c.Amount)
                .ToList();

            var expensesByCategory = expenseLines
                .GroupBy(e => e.Category)
                .Select(g => new CategoryAmount { Label = g.Key, Amount = g.Sum(e => e.Amount) })
                .OrderByDescending(c => c.Amount)
                .ToList();

            // Monthly trend for the chart — one point per calendar month touched
            // by the date range, even if a month has zero activity (keeps the
            // chart's x-axis continuous instead of skipping gaps).
            var monthlyTrend = new List<MonthlyPoint>();
            var cursor = new DateTime(from.Year, from.Month, 1);
            var end = new DateTime(to.Year, to.Month, 1);
            while (cursor <= end)
            {
                var monthLabel = cursor.ToString("MMM yyyy");
                monthlyTrend.Add(new MonthlyPoint
                {
                    Label = monthLabel,
                    Revenue = revenueLines.Where(p => p.PaidOn.Year == cursor.Year && p.PaidOn.Month == cursor.Month).Sum(p => p.Amount),
                    Expenses = expenseLines.Where(e => e.SpentOn.Year == cursor.Year && e.SpentOn.Month == cursor.Month).Sum(e => e.Amount)
                });
                cursor = cursor.AddMonths(1);
            }

            var model = new ProfitLossViewModel
            {
                DateFrom = from,
                DateTo = to,
                RevenueLines = revenueLines,
                ExpenseLines = expenseLines,
                TotalRevenue = revenueLines.Sum(p => p.Amount),
                TotalExpenses = expenseLines.Sum(e => e.Amount),
                RevenueByMethod = revenueByMethod,
                ExpensesByCategory = expensesByCategory,
                MonthlyTrend = monthlyTrend
            };
            return View(model);
        }

        // ===== Bonus: the original quick name/phone tracker, kept as-is =====
        public async Task<IActionResult> Search(string type = "Members", string? q = null)
        {
            ViewData["Title"] = "Quick Search";
            var user = await _userManager.GetUserAsync(User);
            if (user?.GymId == null) return Forbid();
            var gymId = user.GymId.Value;

            if (type != "Members" && type != "Trainers" && type != "Payments") type = "Members";

            var model = new ReportSearchViewModel { Type = type, Query = q };
            var search = (q ?? string.Empty).Trim();

            switch (type)
            {
                case "Trainers":
                    var trainerQuery = _db.Trainers.Where(t => t.GymId == gymId);
                    if (!string.IsNullOrEmpty(search))
                        trainerQuery = trainerQuery.Where(t => t.Name.Contains(search) || (t.Phone != null && t.Phone.Contains(search)));
                    model.Trainers = await trainerQuery.OrderBy(t => t.Name).ToListAsync();
                    break;
                case "Payments":
                    var paymentQuery = _db.Payments.Include(p => p.Member).Where(p => p.GymId == gymId);
                    if (!string.IsNullOrEmpty(search))
                        paymentQuery = paymentQuery.Where(p => p.Member != null && (p.Member.Name.Contains(search) || (p.Member.Phone != null && p.Member.Phone.Contains(search))));
                    model.Payments = await paymentQuery.OrderByDescending(p => p.PaidOn).ToListAsync();
                    break;
                default:
                    var memberQuery = _db.Members.Where(m => m.GymId == gymId && !m.IsDeleted);
                    if (!string.IsNullOrEmpty(search))
                        memberQuery = memberQuery.Where(m => m.Name.Contains(search) || (m.Phone != null && m.Phone.Contains(search)));
                    model.Members = await memberQuery.OrderBy(m => m.Name).ToListAsync();
                    break;
            }
            return View(model);
        }
    }
}
namespace ApexFitness.Models
{
    public class ProfitLossViewModel
    {
        public DateTime DateFrom { get; set; }
        public DateTime DateTo { get; set; }

        public decimal TotalRevenue { get; set; }
        public decimal TotalExpenses { get; set; }
        public decimal Profit => TotalRevenue - TotalExpenses;
        public decimal ProfitMarginPercent => TotalRevenue == 0 ? 0 : Math.Round((Profit / TotalRevenue) * 100, 1);

        public List<Payment> RevenueLines { get; set; } = new();
        public List<Expense> ExpenseLines { get; set; } = new();

        // Breakdown tables — revenue grouped by payment method, expenses by category.
        public List<CategoryAmount> RevenueByMethod { get; set; } = new();
        public List<CategoryAmount> ExpensesByCategory { get; set; } = new();

        // One point per calendar month in the range — feeds the bar chart.
        public List<MonthlyPoint> MonthlyTrend { get; set; } = new();
    }

    public class CategoryAmount
    {
        public string Label { get; set; } = string.Empty;
        public decimal Amount { get; set; }
    }

    public class MonthlyPoint
    {
        public string Label { get; set; } = string.Empty;
        public decimal Revenue { get; set; }
        public decimal Expenses { get; set; }
    }
}

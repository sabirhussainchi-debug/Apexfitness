namespace ApexFitness.Models
{
    public class ExpenseReportViewModel
    {
        public DateTime? DateFrom { get; set; }
        public DateTime? DateTo { get; set; }
        public string? Category { get; set; }

        public List<Expense> Results { get; set; } = new();
        public decimal Total { get; set; }
    }
}

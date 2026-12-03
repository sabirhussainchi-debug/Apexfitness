namespace ApexFitness.Models
{
    public class PaymentReportViewModel
    {
        public DateTime? DateFrom { get; set; }
        public DateTime? DateTo { get; set; }
        public string? Method { get; set; }
        public string? Status { get; set; }
        public string? Query { get; set; }

        public List<Payment> Results { get; set; } = new();
        public decimal TotalPaid { get; set; }
        public decimal TotalDue { get; set; }
    }
}

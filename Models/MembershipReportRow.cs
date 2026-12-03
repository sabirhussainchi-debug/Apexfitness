namespace ApexFitness.Models
{
    public class MembershipReportRow
    {
        public string PlanName { get; set; } = string.Empty;
        public int MemberCount { get; set; }
        public decimal TotalRevenue { get; set; }
    }
    public class MembershipReportViewModel
    {
        public List<MembershipReportRow> Results { get; set; } = new();
    }
}

namespace ApexFitness.Models
{
    public class MemberReportViewModel
    {
        public DateTime? DateFrom { get; set; }
        public DateTime? DateTo { get; set; }
        public string? Status { get; set; } // "" = all
        public string? Query { get; set; }

        public List<Member> Results { get; set; } = new();
    }
}

namespace ApexFitness.Models
{
    public class ReportSearchViewModel
    {
        public string Type { get; set; } = "Members"; // Members | Trainers | Payments
        public string? Query { get; set; }

        public List<Member> Members { get; set; } = new();
        public List<Trainer> Trainers { get; set; } = new();
        public List<Payment> Payments { get; set; } = new();
    }
}

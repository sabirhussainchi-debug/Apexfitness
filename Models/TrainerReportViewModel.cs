namespace ApexFitness.Models
{
    public class TrainerReportViewModel
    {
        public string? Status { get; set; }
        public string? Query { get; set; }

        public List<Trainer> Results { get; set; } = new();
    }
}

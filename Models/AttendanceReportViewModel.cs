namespace ApexFitness.Models
{
    public class AttendanceReportViewModel
    {
        public DateTime? DateFrom { get; set; }
        public DateTime? DateTo { get; set; }
        public string? Query { get; set; }

        public List<Attendance> Results { get; set; } = new();
    }
}

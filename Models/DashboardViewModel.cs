namespace ApexFitness.Models
{
    public class DashboardViewModel
    {
        public int TotalMembers { get; set; }
        public int ActiveTrainers { get; set; }
        public decimal MonthlyRevenue { get; set; }
        public int TodayCheckIns { get; set; }
        public List<RecentMemberRow> RecentMembers { get; set; } = new();
    }

    public class RecentMemberRow
    {
        public string Name { get; set; } = string.Empty;
        public string Plan { get; set; } = string.Empty;
        public DateTime JoinedOn { get; set; }
        public string Status { get; set; } = string.Empty; // Active | Pending | Overdue
    }
}

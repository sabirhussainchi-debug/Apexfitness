namespace ApexFitness.Models
{
    public class NotificationsViewModel
    {
        public List<Member> ExpiringSoonMembers { get; set; } = new();
        public List<Member> ExpiredMembers { get; set; } = new();
        public List<Payment> OverduePayments { get; set; } = new();
        public List<Payment> PendingPayments { get; set; } = new();
        public List<Member> BirthdayTodayMembers { get; set; } = new();
    }
}

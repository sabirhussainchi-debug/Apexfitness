namespace ApexFitness.Models
{
    public class SuperAdminSubscriptionsViewModel
    {
        public List<Gym> Gyms { get; set; } = new List<Gym>();
        public decimal TotalMonthlyRecurringRevenue { get; set; }
        public int ActiveSubscriptionsCount { get; set; }
        public int ExpiredSubscriptionsCount { get; set; }
    }
}

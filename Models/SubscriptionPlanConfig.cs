using System.ComponentModel.DataAnnotations;

namespace ApexFitness.Models
{
    public class SubscriptionPlanConfig
    {
        public int Id { get; set; }

        [Required]
        public string Name { get; set; } = string.Empty;

        public decimal Price { get; set; }

        public int DurationInDays { get; set; }

        public int MaxMembers { get; set; }
    }
}
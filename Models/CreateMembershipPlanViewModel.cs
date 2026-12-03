using System.ComponentModel.DataAnnotations;

namespace ApexFitness.Models
{
    public class CreateMembershipPlanViewModel
    {
        [Required, MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        [Required, Range(1, 60)]
        public int DurationMonths { get; set; } = 1;

        [Required, Range(0, 1000000)]
        public decimal Price { get; set; }

        [MaxLength(300)]
        public string? Description { get; set; }

        public bool IsActive { get; set; } = true;
    }
}

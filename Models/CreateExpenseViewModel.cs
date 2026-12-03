using System.ComponentModel.DataAnnotations;

namespace ApexFitness.Models
{
    public class CreateExpenseViewModel
    {
        [Required, MaxLength(100)]
        public string Category { get; set; } = "General";

        [Required, Range(0.01, 10000000)]
        public decimal Amount { get; set; }

        [Required]
        public DateTime SpentOn { get; set; } = DateTime.UtcNow;

        [MaxLength(200)]
        public string? Notes { get; set; }
    }
}

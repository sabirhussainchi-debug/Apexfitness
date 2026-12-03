using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ApexFitness.Models
{
    public class Expense
    {
        public int Id { get; set; }
        public int GymId { get; set; }
        public Gym? Gym { get; set; }

        [Required, MaxLength(100)]
        public string Category { get; set; } = "General"; // Rent, Electricity, Salary, Equipment, Maintenance, Other

        [Required, Column(TypeName = "decimal(10,2)")]
        public decimal Amount { get; set; }

        public DateTime SpentOn { get; set; } = DateTime.UtcNow;

        [MaxLength(200)]
        public string? Notes { get; set; }
    }
}

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace ApexFitness.Models
{
    public class CafeItem
    {
        public int Id { get; set; }
        public int GymId { get; set; }
        public Gym? Gym { get; set; }

        [Required, MaxLength(150)]
        public string Name { get; set; } = string.Empty;

        [MaxLength(100)]
        public string? Category { get; set; }

        [Required, Column(TypeName = "decimal(10,2)")]
        public decimal Price { get; set; }

        [Required]
        public int StockQuantity { get; set; } = 0;

        public bool IsAvailable { get; set; } = true;
    }
}
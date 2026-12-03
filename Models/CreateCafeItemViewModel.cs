using System.ComponentModel.DataAnnotations;

namespace ApexFitness.Models
{
    public class CreateCafeItemViewModel
    {
        [Required, MaxLength(150)]
        public string Name { get; set; } = string.Empty;

        [MaxLength(100)]
        public string? Category { get; set; }

        [Required, Range(0, 1000000)]
        public decimal Price { get; set; }

        [Required, Range(0, 100000)]
        public int StockQuantity { get; set; } = 0;

        public bool IsAvailable { get; set; } = true;
    }
}

using System.ComponentModel.DataAnnotations;

namespace ApexFitness.Models
{
    public class CreateTrainerViewModel
    {
        [Required, MaxLength(150)]
        public string Name { get; set; } = string.Empty;

        [EmailAddress, MaxLength(200)]
        public string? Email { get; set; }

        [MaxLength(30)]
        public string? Phone { get; set; }

        [MaxLength(150)]
        public string? Specialization { get; set; }

        [Required]
        public TrainerStatus Status { get; set; } = TrainerStatus.Active;
    }
}

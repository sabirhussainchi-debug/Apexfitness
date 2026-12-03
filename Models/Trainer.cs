using System.ComponentModel.DataAnnotations;
using ApexFitness.Models;

namespace ApexFitness.Models
{
    public class Trainer
    {
        public int Id { get; set; }
        public int GymId { get; set; }
        public Gym? Gym { get; set; }

        [Required, MaxLength(150)]
        public string Name { get; set; } = string.Empty;

        [EmailAddress, MaxLength(200)]
        public string? Email { get; set; }

        [MaxLength(30)]
        public string? Phone { get; set; }

        [MaxLength(150)]
        public string? Specialization { get; set; }

        public TrainerStatus Status { get; set; } = TrainerStatus.Active;
        public DateTime JoinedOn { get; set; } = DateTime.UtcNow;
    }
}

using System.ComponentModel.DataAnnotations;

namespace ApexFitness.Models
{
    public class EditGymViewModel
    {
        [Required, MaxLength(150)]
        public string Name { get; set; } = string.Empty;

        [Required, MaxLength(150)]
        public string OwnerName { get; set; } = string.Empty;

        [Required, EmailAddress, MaxLength(200)]
        public string Email { get; set; } = string.Empty;

        [MaxLength(30)]
        public string? Phone { get; set; }

        [MaxLength(300)]
        public string? Address { get; set; }

        [MaxLength(100)]
        public string? City { get; set; }

        [MaxLength(100)]
        public string? Country { get; set; }

        [Required]
        public SubscriptionPlan Plan { get; set; }

        [Required]
        public DateTime ExpiryDate { get; set; }

        [Required]
        public int MaxMembers { get; set; }

        [Required]
        public GymStatus Status { get; set; }
    }
}

using System.ComponentModel.DataAnnotations;

namespace ApexFitness.Models
{
    public class Gym
    {
        public int Id { get; set; }

        [Required, Display(Name = "Gym Name")]
        public string Name { get; set; } = string.Empty;

        [Required, Phone]
        public string Phone { get; set; } = string.Empty;

        [Required, EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required]
        public string Address { get; set; } = string.Empty;

        [Required]
        public string City { get; set; } = string.Empty;

        [Required]
        public string Country { get; set; } = string.Empty;

        [Required, Display(Name = "Opening Time")]
        public TimeSpan OpeningTime { get; set; }

        [Required, Display(Name = "Closing Time")]
        public TimeSpan ClosingTime { get; set; }

        // Optional Info
        public string? GymLogo { get; set; }
        public string? Website { get; set; }
        public string? Description { get; set; }
        [Display(Name = "Postal / ZIP Code")]
        public string? PostalCode { get; set; }
        [Display(Name = "Business / Registration Number")]
        public string? BusinessNumber { get; set; }

        // Subscription & Limits
        public SubscriptionPlan Plan { get; set; }
        public GymStatus Status { get; set; } = GymStatus.Active;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime StartDate { get; set; } = DateTime.UtcNow;
        public DateTime ExpiryDate { get; set; }

        // Which admin-created plan template this gym was signed up under
        public int? SubscriptionPlanId { get; set; }
        public SubscriptionPlanConfig? PlanTemplate { get; set; }

        // Resource Caps based on Plan
        public int MaxMembers { get; set; } = 100;
        public int MaxTrainers { get; set; } = 5;
        public int MaxStaff { get; set; } = 3;
        public int MaxClasses { get; set; } = 20;

        // Relationships
        public string OwnerName { get; set; } = string.Empty; // Cached for quick display
        public ICollection<ApplicationUser> Users { get; set; } = new List<ApplicationUser>();
        public ICollection<Member> Members { get; set; } = new List<Member>();
        public ICollection<Trainer> Trainers { get; set; } = new List<Trainer>();
    }

    public enum SubscriptionPlan
    {
        Trial,
        Monthly,
        Professional,
        Yearly,
        Lifetime
    }

    public enum GymStatus
    {
        Active,
        Suspended,
        Expired,
        Trial
    }
}
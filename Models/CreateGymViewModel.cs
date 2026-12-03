using System.ComponentModel.DataAnnotations;

namespace ApexFitness.Models
{
    public class CreateGymViewModel
    {
        // --- Gym Information ---
        [Required, Display(Name = "Gym Name")]
        public string Name { get; set; } = string.Empty;

        [Required, Phone, Display(Name = "Gym Phone")]
        public string Phone { get; set; } = string.Empty;

        [Required, EmailAddress, Display(Name = "Gym Email")]
        public string Email { get; set; } = string.Empty;

        [Required]
        public string Address { get; set; } = string.Empty;

        [Required]
        public string City { get; set; } = string.Empty;

        [Required]
        public string Country { get; set; } = string.Empty;

        [Required, Display(Name = "Opening Time")]
        public TimeSpan OpeningTime { get; set; } = new TimeSpan(6, 0, 0); // Default 6:00 AM

        [Required, Display(Name = "Closing Time")]
        public TimeSpan ClosingTime { get; set; } = new TimeSpan(22, 0, 0); // Default 10:00 PM

        public string? GymLogo { get; set; }
        public string? Website { get; set; }
        public string? Description { get; set; }
        [Display(Name = "Postal / ZIP Code")]
        public string? PostalCode { get; set; }
        [Display(Name = "Business Number")]
        public string? BusinessNumber { get; set; }


        // --- Owner Information ---
        [Required, Display(Name = "First Name")]
        public string OwnerFirstName { get; set; } = string.Empty;

        [Required, Display(Name = "Last Name")]
        public string OwnerLastName { get; set; } = string.Empty;

        [Required, EmailAddress, Display(Name = "Owner Login Email")]
        public string OwnerEmail { get; set; } = string.Empty;

        [Required, Phone, Display(Name = "Owner Phone")]
        public string OwnerPhone { get; set; } = string.Empty;

        [Required, Display(Name = "Username")]
        public string OwnerUsername { get; set; } = string.Empty;

        [Required, DataType(DataType.Password), Display(Name = "Password")]
        public string OwnerPassword { get; set; } = string.Empty;

        [Display(Name = "CNIC / ID Number")]
        public string? OwnerCnic { get; set; }


        // --- Subscription Assignment ---
        [Required, Display(Name = "Subscription Plan")]
        public SubscriptionPlan Plan { get; set; }

        [Required, Display(Name = "Subscription Duration (Months/Years)")]
        public int DurationMonths { get; set; } = 1;

        public int SubscriptionPlanId { get; set; }
    }
}
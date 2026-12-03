using Microsoft.AspNetCore.Identity;

namespace ApexFitness.Models
{
    // Extends the default Identity user with a couple of extra profile fields.
    public class ApplicationUser : IdentityUser
    {
        public string FullName { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Tenant link. NULL = Super Admin (not tied to any single gym).
        // Every gym-level user (Owner, Manager, Receptionist, Trainer) has this set.
        public int? GymId { get; set; }
        public Gym? Gym { get; set; }
    }
}

using System.ComponentModel.DataAnnotations;

namespace ApexFitness.Models
{
    public class CreateMemberViewModel
    {
        [Required, MaxLength(150)]
        public string Name { get; set; } = string.Empty;

        [EmailAddress, MaxLength(200)]
        public string? Email { get; set; }

        [MaxLength(30)]
        public string? Phone { get; set; }

        [Required, MaxLength(100)]
        public string PlanName { get; set; } = "Basic";

        public DateTime? PlanExpiresOn { get; set; }

        [Required]
        public MemberStatus Status { get; set; } = MemberStatus.Active;
    }
}

using System.ComponentModel.DataAnnotations;

namespace ApexFitness.Models
{
    public class Member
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

        [MaxLength(100)]
        public string PlanName { get; set; } = "Basic";

        public DateTime JoinedOn { get; set; } = DateTime.UtcNow;
        public DateTime? PlanExpiresOn { get; set; }

        public MemberStatus Status { get; set; } = MemberStatus.Active;

        // Soft delete — Attendance and Payment history reference MemberId with
        // ON DELETE RESTRICT, so a member with any history can never be hard-deleted
        // without breaking that history. Removing a member just hides them from
        // active lists/dropdowns; their name still shows correctly on old records.
        public bool IsDeleted { get; set; } = false;

        // Face recognition — stores the 128-number face descriptor as JSON
        // (e.g. "[0.023,-0.11,...]"), produced client-side by face-api.js.
        // No actual photo is ever stored, only this numeric fingerprint.
        [MaxLength(4000)]
        public string? FaceDescriptor { get; set; }
    }

    public enum MemberStatus
    {
        Active,
        Pending,
        Overdue,
        Expired
    }
}
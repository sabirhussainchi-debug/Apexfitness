using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ApexFitness.Models
{
    public class Payment
    {
        public int Id { get; set; }
        public int GymId { get; set; }
        public Gym? Gym { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal Discount { get; set; } = 0.00m;
        public int MemberId { get; set; }
        public Member? Member { get; set; }

        // Snapshot of the plan name at time of payment — a plan can be renamed/deleted
        // later without corrupting old payment records.
        [MaxLength(100)]
        public string? MembershipPlanName { get; set; }

        [Required, Column(TypeName = "decimal(10,2)")]
        public decimal Amount { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal DueAmount { get; set; } = 0;

        [Required, MaxLength(30)]
        public string Method { get; set; } = "Cash"; // Cash, JazzCash, Easypaisa, Bank Transfer, Card

        public PaymentStatus Status { get; set; } = PaymentStatus.Paid;

        // Auto-generated after insert, e.g. RCP-00001 — see PaymentsController.
        [MaxLength(30)]
        public string ReceiptNumber { get; set; } = string.Empty;

        public DateTime PaidOn { get; set; } = DateTime.UtcNow;

        [MaxLength(200)]
        public string? Notes { get; set; }
    }

    public enum PaymentStatus
    {
        Paid,
        Partial,
        Due
    }
}


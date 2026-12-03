using System.ComponentModel.DataAnnotations;

namespace ApexFitness.Models
{
    public class CreatePaymentViewModel
    {
        [Required]
        public int MemberId { get; set; }

        public int? MembershipPlanId { get; set; }

        [Required, Range(0, 10000000)]
        public decimal Amount { get; set; }

        [Range(0, 10000000)]
        public decimal DueAmount { get; set; } = 0;

        [Range(0, 100, ErrorMessage = "Discount must be between 0% and 100%.")]
        public decimal Discount { get; set; } = 0.00m;

        [Required, MaxLength(30)]
        public string Method { get; set; } = "Cash";

        [MaxLength(200)]
        public string? Notes { get; set; }

        public List<Member> AvailableMembers { get; set; } = new();
        public List<MembershipPlan> AvailablePlans { get; set; } = new();

        // Only used to redisplay the value when a validation error sends the form back.
        public string? ExistingReceiptNumber { get; set; }
    }
}

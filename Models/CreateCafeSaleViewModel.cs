using System.ComponentModel.DataAnnotations;

namespace ApexFitness.Models
{
    public class CreateCafeSaleViewModel
    {
        [Required]
        public RecipientType Recipient { get; set; } = RecipientType.Member;

        public int? MemberId { get; set; }
        public int? TrainerId { get; set; }

        [Required]
        public int CafeItemId { get; set; }

        [Required, Range(1, 10000)]
        public int Quantity { get; set; } = 1;

        // Populated by the controller so the view can render dropdowns.
        public List<Member> AvailableMembers { get; set; } = new();
        public List<Trainer> AvailableTrainers { get; set; } = new();
        public List<CafeItem> AvailableItems { get; set; } = new();
    }
}

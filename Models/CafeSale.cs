using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ApexFitness.Models
{
    public class CafeSale
    {
        public int Id { get; set; }
        public int GymId { get; set; }
        public Gym? Gym { get; set; }

        public int CafeItemId { get; set; }
        public CafeItem? CafeItem { get; set; }

        // Item can be given to EITHER a Member OR a Trainer — never both.
        // Recipient type tells the view/controller which one applies.
        public RecipientType Recipient { get; set; } = RecipientType.Member;

        public int? MemberId { get; set; }
        public Member? Member { get; set; }

        public int? TrainerId { get; set; }
        public Trainer? Trainer { get; set; }

        [Required]
        public int Quantity { get; set; } = 1;

        [Required, Column(TypeName = "decimal(10,2)")]
        public decimal TotalAmount { get; set; }

        public DateTime SoldOn { get; set; } = DateTime.UtcNow;
    }

    public enum RecipientType
    {
        Member,
        Trainer
    }

}


using System.ComponentModel.DataAnnotations;

namespace ApexFitness.Models
{
    public class CreateAttendanceViewModel
    {
        [Required]
        public int MemberId { get; set; }

        // Populated by the controller so the view can render a member dropdown.
        public List<Member> AvailableMembers { get; set; } = new();
    }
}

using System.ComponentModel.DataAnnotations;

namespace ApexFitness.Models
{
    public class CreateClassViewModel
    {
        [Required, MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        public int? TrainerId { get; set; }

        [Required, MaxLength(20)]
        public string DayOfWeek { get; set; } = "Monday";

        [Required]
        public TimeSpan StartTime { get; set; } = new TimeSpan(9, 0, 0);

        [Required, Range(1, 500)]
        public int Capacity { get; set; } = 20;

        // Populated by the controller so the view can render a trainer dropdown.
        public List<Trainer> AvailableTrainers { get; set; } = new();
    }
}

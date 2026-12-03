using System.ComponentModel.DataAnnotations;

namespace ApexFitness.Models
{
    public class GymClass
    {
        public int Id { get; set; }
        public int GymId { get; set; }
        public Gym? Gym { get; set; }

        [Required, MaxLength(100)]
        public string Name { get; set; } = string.Empty; // e.g. "Yoga", "CrossFit"

        public int? TrainerId { get; set; }
        public Trainer? Trainer { get; set; }

        [Required, MaxLength(20)]
        public string DayOfWeek { get; set; } = "Monday";

        [Required]
        public TimeSpan StartTime { get; set; } = new TimeSpan(9, 0, 0);

        [Required]
        public int Capacity { get; set; } = 20;
    }
}

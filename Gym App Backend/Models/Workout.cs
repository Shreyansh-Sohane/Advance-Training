using System.ComponentModel.DataAnnotations;

namespace Gym_App_Backend.Models
{
    public class Workout
    {
        [Key]
        public Guid WorkoutId { get; set; } = Guid.NewGuid();
        public string WorkoutName { get; set; }

        public Guid UserId { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public User User { get; set; } //Done

        public ICollection<Exercise> Exercises { get; set; } // Done

    }
}

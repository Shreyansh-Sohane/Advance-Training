namespace Gym_App_Backend.Models
{
    public class Exercise
    {
        public Guid ExerciseId { get; set; } = Guid.NewGuid();

        public Guid WorkoutId { get; set; }
        public string ExerciseName {  get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public Workout Workout { get; set; } // Done
        public ICollection<Set> Sets { get; set; } // Done

    }
}

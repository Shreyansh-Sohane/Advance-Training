namespace Gym_App_Backend.Models
{
    public class Set
    {
        public Guid SetId { get; set; } = Guid.NewGuid();
        public Guid ExerciseId { get; set; } 

        public int Reps { get; set; }

        public int Weight { get; set; }
        public Exercise Exercise { get; set; } // Done

    }
}

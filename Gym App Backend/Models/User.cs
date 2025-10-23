using System.ComponentModel.DataAnnotations;

namespace Gym_App_Backend.Models
{
    public class User
    {
        public Guid UserId { get; set; } = Guid.NewGuid();
        public string Username { get; set; }

        public string HashedPassword { get; set; }

        public string MobileNumber { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public ICollection<GymOwner> OwnedGyms { get; set; }   // Done
        public ICollection<GymMember> GymMembers { get; set; } // Done
        public ICollection<Workout> Workouts { get; set; }  // Done
    }
}

using System.ComponentModel.DataAnnotations.Schema;

namespace Gym_App_Backend.Models
{
    public class GymMember
    {
        public Guid UserId { get; set; }
        public Guid GymId { get; set; }

        public DateTime JoinedAt { get; set; } = DateTime.UtcNow;

        public int LongestStreak { get; set; } = 0;

        public int CurrentStreak { get; set; } = 0;

        public DateTime LastGymDate { get; set; }
        
        public User User { get; set; } // Done

        public Gym Gym { get; set; }  // Done
         
        public ICollection<Attendance> Attendances { get; set; } // Done 

    }
}

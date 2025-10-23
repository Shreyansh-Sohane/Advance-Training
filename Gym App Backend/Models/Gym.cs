using System.ComponentModel.DataAnnotations;

namespace Gym_App_Backend.Models
{
    public class Gym
    {
        public Guid GymId { get; set; } = Guid.NewGuid();

        public string GymName { get; set; }

        public string GymLocation { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public ICollection<GymOwner> Owners { get; set; }    // Done
        public ICollection<GymMember> Members {  get; set; } // Done
        
    }
}

using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace Gym_App_Backend.Models
{
    public class GymOwner
    {
        public Guid UserId { get; set; }
        public Guid GymId { get; set; }
        public User User { get; set; }  // Done
        public Gym Gym { get; set; }  // Done
    }
}

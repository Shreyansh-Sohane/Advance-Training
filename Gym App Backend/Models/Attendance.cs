namespace Gym_App_Backend.Models
{
    public class Attendance
    {

        public Guid UserId { get; set; }
        public Guid GymId { get; set; }
        public DateTime Date { get; set; } = DateTime.UtcNow;

        public GymMember GymMember { get; set; } // Done
    }
}

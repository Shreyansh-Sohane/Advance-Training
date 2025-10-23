using Gym_App_Backend.data;
using Gym_App_Backend.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.Security.Claims;

namespace Gym_App_Backend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AttendanceController : ControllerBase
    {
        private readonly AppDbContext _context;

        public AttendanceController(AppDbContext context)
        {
            _context = context;
        }

        [HttpPost("AddAttendance")]
        public async Task<IActionResult> AddAttendance([FromBody] AddAttendanceRequest request)
        {
            var userIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (!Guid.TryParse(userIdString, out var userId))
            {
                return Unauthorized("Invalid user ID");
            }

            if (!Guid.TryParse(request.GymId, out var gymId))
            {
                return BadRequest("Invalid gym ID");
            }

            var gymMember = await _context.GymMembers
                .FirstOrDefaultAsync(gm => gm.UserId == userId && gm.GymId == gymId);

            if (gymMember == null)
            {
                return NotFound("No gym membership found for the user");
            }

            var now = DateTime.UtcNow;

            var alreadyCheckedInToday = await _context.Attendances
                .AnyAsync(a => a.UserId == userId && a.GymId == gymId && a.Date.Date == now.Date);

            if (alreadyCheckedInToday)
            {
                return BadRequest("Attendance already marked for today");
            }

            // Check streak logic
            if ((now.Date - gymMember.LastGymDate.Date).TotalDays == 1)
            {
                gymMember.CurrentStreak += 1;
                gymMember.LongestStreak = Math.Max(gymMember.CurrentStreak, gymMember.LongestStreak);
            }
            else if ((now.Date - gymMember.LastGymDate.Date).TotalDays > 1)
            {
                gymMember.CurrentStreak = 1; // Restart streak
            }

            gymMember.LastGymDate = now;

            var attendance = new Attendance
            {
                GymId = gymId,
                UserId = userId,
                Date = now
            };


            _context.Attendances.Add(attendance);
            await _context.SaveChangesAsync();

            return Ok("Attendance added successfully");
        }

        public class AddAttendanceRequest
        {
            [Required]
            public required string GymId { get; set; }
        }
    }
}

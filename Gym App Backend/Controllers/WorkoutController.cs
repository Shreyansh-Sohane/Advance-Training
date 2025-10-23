using Gym_App_Backend.data;
using Gym_App_Backend.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using static Gym_App_Backend.Controllers.GymController;

namespace Gym_App_Backend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class WorkoutController : ControllerBase
    {
        AppDbContext _context;
        WorkoutController(AppDbContext context) 
        {
            _context = context;
        }

        [HttpPost("AddWorkout")]
        [Authorize]
        public async Task<IActionResult> AddWorkout([FromBody] AddWorkoutRequest  request)
        {
            if (string.IsNullOrWhiteSpace(request.WorkoutName) )
                return BadRequest("Workout Name is required.");

            var userIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (!Guid.TryParse(userIdString, out var userId))
            {
                throw new Exception("Invalid user ID");
            }

            var workout = new Workout
            {
                UserId = userId,
                WorkoutName = request.WorkoutName,
            };

            _context.Workouts.Add(workout);
            await _context.SaveChangesAsync();

            return Ok(new
            {
                userId = workout.UserId,
                workoutName = workout.WorkoutName
            });
        }

        [HttpDelete("{workoutId}")]
        [Authorize]
        public async Task<IActionResult> DeleteWorkout(Guid workoutId)
        {
            if (workoutId == Guid.Empty)
                return BadRequest("Workout ID is required.");

            var userIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!Guid.TryParse(userIdString, out var userId))
                return Unauthorized("Invalid user.");

            var workout = await _context.Workouts.FindAsync(workoutId);
            if (workout == null)
                return NotFound("Workout not found.");

            if (workout.UserId != userId)
                return Forbid("You are not allowed to delete this workout.");

            _context.Workouts.Remove(workout);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Workout deleted successfully." });
        }


        [HttpPut("{workoutId}")]
        [Authorize]
        public async Task<IActionResult> UpdateWorkout(Guid workoutId, [FromBody] UpdateWorkoutRequest request)
        {
            if (workoutId == Guid.Empty)
                return BadRequest("Workout ID is required.");

            if (string.IsNullOrWhiteSpace(request.NewWorkoutName))
                return BadRequest("New workout name is required.");

            var userIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!Guid.TryParse(userIdString, out var userId))
                return Unauthorized("Invalid user.");

            var workout = await _context.Workouts.FindAsync(workoutId);
            if (workout == null)
                return NotFound("Workout not found.");

            if (workout.UserId != userId)
                return Forbid("You are not allowed to update this workout.");

            workout.WorkoutName = request.NewWorkoutName;
            _context.Workouts.Update(workout);
            await _context.SaveChangesAsync();

            return Ok(new
            {
                message = "Workout updated successfully.",
                workoutId = workout.WorkoutId,
                updatedName = workout.WorkoutName
            });
        }
        public class UpdateWorkoutRequest
        {
            public string NewWorkoutName { get; set; }
        }
        public class AddWorkoutRequest
        {
            public string WorkoutName { get; set; }
        }
    }
}

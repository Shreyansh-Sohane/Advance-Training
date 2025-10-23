using Gym_App_Backend.data;
using Gym_App_Backend.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;
using System.Security.Claims;

namespace Gym_App_Backend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SetController : ControllerBase
    {
        private readonly AppDbContext _context;

        public SetController(AppDbContext context)
        {
            _context = context;
        }

        [HttpPost("AddSet")]
        [Authorize]
        public async Task<IActionResult> AddSet([FromBody] AddSetRequest request)
        {
            if (string.IsNullOrEmpty(request.ExerciseId) || request.Reps <= 0 || request.Weight < 0)
                return BadRequest("ExerciseId, Reps, and Weight are required and must be valid.");

            if (!Guid.TryParse(request.ExerciseId, out var exerciseId))
                return BadRequest("Invalid Exercise ID format.");

            var userIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!Guid.TryParse(userIdString, out var userId))
                return Unauthorized("Invalid user.");

            var exercise = await _context.Exercises.FindAsync(exerciseId);
            if (exercise == null) return NotFound("Exercise not found.");

            var workout = await _context.Workouts.FindAsync(exercise.WorkoutId);
            if (workout == null) return NotFound("Workout not found.");
            if (workout.UserId != userId) return Forbid("Not authorized.");

            var set = new Set
            {
                ExerciseId = exerciseId,
                Reps = request.Reps,
                Weight = request.Weight
            };

            _context.Sets.Add(set);
            await _context.SaveChangesAsync();

            return Ok(new { set.SetId, set.Reps, set.Weight, set.ExerciseId });
        }

        [HttpPut("UpdateSet/{setId}")]
        [Authorize]
        public async Task<IActionResult> UpdateSet(Guid setId, [FromBody] UpdateSetRequest request)
        {
            var userIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!Guid.TryParse(userIdString, out var userId))
                return Unauthorized("Invalid user.");

            var set = await _context.Sets.FindAsync(setId);
            if (set == null) return NotFound("Set not found.");

            var exercise = await _context.Exercises.FindAsync(set.ExerciseId);
            var workout = await _context.Workouts.FindAsync(exercise!.WorkoutId);
            if (workout!.UserId != userId) return Forbid("Not authorized.");

            set.Reps = request.Reps;
            set.Weight = request.Weight;
            await _context.SaveChangesAsync();

            return Ok(new { message = "Set updated successfully.", set });
        }

        [HttpDelete("DeleteSet/{setId}")]
        [Authorize]
        public async Task<IActionResult> DeleteSet(Guid setId)
        {
            var userIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!Guid.TryParse(userIdString, out var userId))
                return Unauthorized("Invalid user.");

            var set = await _context.Sets.FindAsync(setId);
            if (set == null) return NotFound("Set not found.");

            var exercise = await _context.Exercises.FindAsync(set.ExerciseId);
            var workout = await _context.Workouts.FindAsync(exercise.WorkoutId);
            if (workout.UserId != userId) return Forbid("Not authorized.");

            _context.Sets.Remove(set);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Set deleted successfully." });
        }

        public class AddSetRequest
        {
            public required  string ExerciseId { get; set; }
            public int Reps { get; set; }
            public int Weight { get; set; }
        }

        public class UpdateSetRequest
        {
            public int Reps { get; set; }
            public int Weight { get; set; }
        }
    }
}

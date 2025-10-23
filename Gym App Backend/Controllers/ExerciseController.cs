using Gym_App_Backend.data;
using Gym_App_Backend.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using static Gym_App_Backend.Controllers.GymController;

namespace Gym_App_Backend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ExerciseController : ControllerBase
    {
        public readonly AppDbContext _context ;

        ExerciseController(AppDbContext context)
        {
            _context = context;
        }


        [HttpPost("AddExercise")]
        [Authorize]
        public async Task<IActionResult> AddExercise([FromBody] AddExerciseRequest request)
        {
            if (string.IsNullOrEmpty(request.ExerciseName))
            {
                return BadRequest("Exercise name is required");
            }

            if (!Guid.TryParse(request.WorkoutId, out var workoutId))
                return Unauthorized("Invalid workout Id.");

            var userIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (!Guid.TryParse(userIdString, out var userId))
            {
                throw new Exception("Invalid user ID");
            }


            var workout = await _context.Workouts.FindAsync(workoutId);

            if (workout == null)
            {
                return NotFound("No workout found");
            }

            if (workout.UserId != userId)
            {
                return Forbid("You are not authorized to add exercise to this workout");
            }

            var exercise = new Exercise
            {
                ExerciseName = request.ExerciseName,
                WorkoutId = workoutId
            };

            _context.Exercises.Add(exercise);
            await _context.SaveChangesAsync();
            return Ok(new { exercise.ExerciseId, exercise.ExerciseName });

        }

        [HttpDelete("{exerciseId}")]
        [Authorize]
        public async Task<IActionResult> DeleteExercise(Guid exerciseId)
        {
            if (exerciseId == Guid.Empty)
            {
                return BadRequest("Exercise Id is required.");
            }

            var exercise = await _context.Exercises.FindAsync(exerciseId);

            if (exercise == null)
            {
                return NotFound("Exercise not found.");
            }

            var userIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (!Guid.TryParse(userIdString, out var userId))
            {
                throw new Exception("Invalid user ID.");
            }

            var workout = await _context.Workouts.FindAsync(exercise.WorkoutId);

            if (workout == null || workout.UserId != userId)
            {
                return Forbid("You are not authorized to delete this exercise.");
            }

            _context.Exercises.Remove(exercise);
            await _context.SaveChangesAsync();

            return Ok("Exercise deleted successfully.");
        }

        public class AddExerciseRequest
        {
            public string ExerciseName { get; set; }
            public string WorkoutId { get; set; }
        }
    }
}

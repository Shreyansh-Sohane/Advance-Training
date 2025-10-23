using Gym_App_Backend.data;
using Gym_App_Backend.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.Security.Claims;

namespace Gym_App_Backend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class GymController : ControllerBase
    {
        private readonly AppDbContext _context;

        public GymController(AppDbContext context)
        {
            _context = context;
        }

        [HttpPost("CreateGym")]
        [Authorize]
        public async Task<IActionResult> CreateGym([FromBody] CreateGymRequest request)
        {

            var newGym = new Gym
            {
                GymName = request.GymName,
                GymLocation = request.GymLocation,
            };

            _context.Gyms.Add(newGym);
            await _context.SaveChangesAsync();

            var userIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (!Guid.TryParse(userIdString, out var userId))
            {
                throw new Exception("Invalid user ID");
            }

            var gymOwner = new GymOwner
            {
                GymId = newGym.GymId,
                UserId = userId
            };

            _context.GymOwners.Add(gymOwner);
            await _context.SaveChangesAsync(); 

            return Ok(new
            {
                gymId = newGym.GymId,
                gymName = newGym.GymName,
                location = newGym.GymLocation,
            });
        }


        [HttpPost("AddMember")]
        [Authorize]
        public async Task<IActionResult> AddMember([FromBody] AddGymMemberRequest request)
        {
            if (!Guid.TryParse(request.GymId, out var gymId))
                return BadRequest("Invalid Gym ID format.");

            var gym = await _context.Gyms.FirstOrDefaultAsync(g => g.GymId == gymId);
            if (gym == null)
                return NotFound("Gym not found.");

            var userIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!Guid.TryParse(userIdString, out var ownerId))
                return Unauthorized("Invalid or missing user token.");

            bool isOwnerAuthorized = await _context.GymOwners
                .AnyAsync(go => go.GymId == gymId && go.UserId == ownerId);

            if (!isOwnerAuthorized)
                return Forbid("You are not authorized to add members to this gym.");

            var user = await _context.Users.FirstOrDefaultAsync(u => u.MobileNumber == request.PhoneNumber);
            if (user == null)
                return NotFound("User with the given phone number not found. Ask them to register first.");

            bool isAlreadyMember = await _context.GymMembers
                .AnyAsync(gm => gm.GymId == gymId && gm.UserId == user.UserId);

            if (isAlreadyMember)
                return Conflict("User is already a member of this gym.");

            var newGymMember = new GymMember
            {
                GymId = gymId,
                UserId = user.UserId
            };

            _context.GymMembers.Add(newGymMember);
            await _context.SaveChangesAsync();

            return Ok(new
            {
                message = "Member added successfully.",
                member = new
                {
                    userId = user.UserId,
                    name = user.Username,
                    phone = user.MobileNumber,
                    gymId = gym.GymId,
                    gymName = gym.GymName
                }
            });
        }


        [HttpPost("RemoveMember")]
        [Authorize]
        public async Task<IActionResult> RemoveMember([FromBody] AddGymMemberRequest request)
        {

            if (!Guid.TryParse(request.GymId, out var gymId))
                return BadRequest("Invalid Gym ID format.");

            var gym = await _context.Gyms.FirstOrDefaultAsync(g => g.GymId == gymId);
            if (gym == null)
                return NotFound("Gym not found.");

            var userIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!Guid.TryParse(userIdString, out var ownerId))
                return Unauthorized("Invalid or missing user token.");

            bool isOwnerAuthorized = await _context.GymOwners
                .AnyAsync(go => go.GymId == gymId && go.UserId == ownerId);

            if (!isOwnerAuthorized)
                return Forbid("You are not authorized to remove members from this gym.");

            var user = await _context.Users.FirstOrDefaultAsync(u => u.MobileNumber == request.PhoneNumber);
            if (user == null)
                return NotFound("User with the given phone number not found. Ask them to register first.");

            bool isMember = await _context.GymMembers
                .AnyAsync(gm => gm.GymId == gymId && gm.UserId == user.UserId);

            if (!isMember)
                return Conflict("User is not a member of this gym.");

            int rowsAffected = await _context.GymMembers
                .Where(gm => gm.GymId == gymId && gm.UserId == user.UserId)
                .ExecuteDeleteAsync();

            if (rowsAffected == 0)
                return StatusCode(500, "Failed to remove the member from the gym.");

            return Ok(new
            {
                message = "Member deleted successfully."
            });
        }

        

        public class AddGymMemberRequest
        {
            [Required]
            public required string PhoneNumber { get; set; }
            
            public required string GymId { get; set; }
        }

        public class CreateGymRequest
        {
            [Required]
            public required string GymName { get; set; }

            [Required]
            public required string GymLocation { get; set; }
        }
    }
}

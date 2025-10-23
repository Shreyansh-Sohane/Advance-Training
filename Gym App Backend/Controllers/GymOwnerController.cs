using Gym_App_Backend.data;
using Gym_App_Backend.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace Gym_App_Backend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class GymOwnerController : ControllerBase
    {
        public readonly AppDbContext _context ; 
        GymOwnerController(AppDbContext context)
        {
            _context = context;
        }

        [HttpPost("GetAllMember")]
        [Authorize]
        public async Task<IActionResult> GetAllMember([FromBody] GetAllMembersRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.GymId))
                return BadRequest("Gym ID is required.");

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
                return Forbid("You are not authorized to view members from this gym.");


            var members = await _context.GymMembers.Where(gm => gm.GymId == gymId).ToListAsync();

            return Ok(new
            {
                message = "Member deleted successfully."
            });
        }


        public class GetAllMembersRequest
        {
            public string GymId { get; set; }
        }

    }
}

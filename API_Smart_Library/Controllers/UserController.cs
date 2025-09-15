using API_Smart_Library.Models;
using API_Smart_Library.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API_Smart_Library.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = nameof(Role.ADMIN))]
    public class UserController : ControllerBase
    {
        private readonly IUserService _userService;

        public UserController(IUserService userService)
        {
            _userService = userService;
        }

        // This method was already async, no changes needed.
        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var users = await _userService.GetAllAsync();
            return Ok(users);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            var user = await _userService.GetByIdAsync(id);
            if (user == null)
            {
                // NotFound is more appropriate than BadRequest when an item doesn't exist.
                return NotFound($"User with ID {id} not found.");
            }
            return Ok(user);
        }

        [HttpPost]
        public async Task<IActionResult> Post([FromBody] User user)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var addedUser = await _userService.CreateAsync(user);
            // It's good practice to return the location of the newly created resource.
            return CreatedAtAction(nameof(Get), new { id = addedUser.UserId }, addedUser);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] User user)
        {
            // Ensure the ID from the route matches the ID in the user object.
            if (id != user.UserId)
            {
                return BadRequest("ID mismatch between route and body.");
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var existingUser = await _userService.GetByIdAsync(id);
            if (existingUser == null)
            {
                return NotFound($"User with ID {id} not found.");
            }

            await _userService.UpdateAsync(user);

            // NoContent is a standard response for a successful update with no content to return.
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var success = await _userService.DeleteAsync(id);
            if (!success)
            {
                // If deletion fails (e.g., user not found), return NotFound.
                return NotFound($"User with ID {id} not found.");
            }

            // Return NoContent for a successful deletion.
            return NoContent();
        }
    }
}

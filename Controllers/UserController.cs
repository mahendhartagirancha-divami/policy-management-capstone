using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using CapstoneProject.Dtos;
using CapstoneProject.Services;
using System.Security.Claims;

namespace CapstoneProject.Controllers
{
    [ApiController]
    [ServiceFilter(typeof(CapstoneProject.GlobalFilters.GlobalResponseFilter))]
    [ServiceFilter(typeof(CapstoneProject.Filters.GlobalExceptionFilter))]
    [ServiceFilter(typeof(CapstoneProject.Filters.GlobalTimeActionFilter))]
    [Route("api/users")]
    public class UserController : ControllerBase
    {
        private readonly IUserService userService;

        public UserController(IUserService _userService)
        {
            this.userService = _userService;
        }

        // GET: api/users
        [HttpGet]
        public async Task<IActionResult> GetAllUsers()
        {
            var users = await this.userService.GetAllUsers();
            return Ok(users);
        }

        // GET: api/users/{id}
        [HttpGet("{id}")]
        public async Task<IActionResult> GetUserById(int id)
        {
            var user = await this.userService.GetUserById(id);
            if (user == null)
                return NotFound(new { message = $"User with id {id} not found" });

            return Ok(user);
        }

        // POST: api/users
        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> CreateUser([FromBody] CreateUserDto createUserDto)
        {
            if (!ModelState.IsValid)
            {
                var errors = ModelState
                    .Where(x => x.Value?.Errors.Count > 0)
                    .ToDictionary(
                        kvp => kvp.Key,
                        kvp => kvp.Value?.Errors.Select(e => e.ErrorMessage).ToArray()
                    );
                return BadRequest(new { message = "Validation failed", errors });
            }

            var createdUser = await this.userService.CreateUser(createUserDto);
            return CreatedAtAction(nameof(GetUserById), new { id = createdUser.Id }, createdUser);
        }

        // PUT: api/users/{id}
        [HttpPut("{id}")]
        [Authorize]
        public async Task<IActionResult> UpdateUser(int id, [FromBody] UpdateUserDto updateUserDto)
        {
            // Get current user's ID from JWT token
            var currentUserId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var currentUserRole = User.FindFirst(ClaimTypes.Role)?.Value;

            // Check if user is either Admin or updating their own account
            if (currentUserRole != "Admin" && currentUserId != id.ToString())
            {
                return Forbid();
            }

            if (!ModelState.IsValid)
            {
                var errors = ModelState
                    .Where(x => x.Value?.Errors.Count > 0)
                    .ToDictionary(
                        kvp => kvp.Key,
                        kvp => kvp.Value?.Errors.Select(e => e.ErrorMessage).ToArray()
                    );
                return BadRequest(new { message = "Validation failed", errors });
            }

            var updatedUser = await this.userService.UpdateUser(id, updateUserDto);
            if (updatedUser == null)
                return NotFound(new { message = $"User with id {id} not found" });

            return Ok(updatedUser);
        }
    }
}

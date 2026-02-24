using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using UserAuth.Application.DTOs;
using UserAuth.Application.Interfaces;

namespace UserAuth.Api.Controllers
{
    /// <summary>
    /// Handles user registration, authentication, and profile retrieval.
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        /// <summary>
        /// Registers a new user account.
        /// </summary>
        /// <param name="request">Registration details including name, email, and password.</param>
        /// <returns>The created user's profile on success, or 409 Conflict if the email is taken.</returns>
        [HttpPost("register")]
        [AllowAnonymous]
        public async Task<IActionResult> Register([FromBody] RegisterRequest request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var result = await _authService.RegisterAsync(request);
            if (result == null)
            {
                return Conflict(new { message = "A user with this email address already exists." });
            }

            return CreatedAtAction(nameof(GetUserDetails), null, result);
        }

        /// <summary>
        /// Authenticates a user and returns a JWT bearer token.
        /// </summary>
        /// <param name="request">Email and password credentials.</param>
        /// <returns>A JWT token on success, or 401 Unauthorized on invalid credentials.</returns>
        [HttpPost("login")]
        [AllowAnonymous]
        public async Task<IActionResult> Login([FromBody] LoginRequest request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var result = await _authService.LoginAsync(request);
            if (result == null)
            {
                return Unauthorized(new { message = "Invalid email or password." });
            }

            return Ok(result);
        }

        /// <summary>
        /// Returns the authenticated user's profile information.
        /// Requires a valid JWT bearer token in the Authorization header.
        /// </summary>
        [HttpGet("me")]
        [Authorize]
        public async Task<IActionResult> GetUserDetails()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)
                              ?? User.FindFirst("sub");

            if (userIdClaim == null || !Guid.TryParse(userIdClaim.Value, out var userId))
            {
                return Unauthorized(new { message = "Invalid token." });
            }

            var result = await _authService.GetUserDetailsAsync(userId);
            if (result == null)
            {
                return NotFound(new { message = "User not found." });
            }

            return Ok(result);
        }
    }
}

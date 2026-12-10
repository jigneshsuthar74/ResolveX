using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using ResolveX.Services;
using ResolveX.DTOs.Auth;
using System.Security.Claims;

namespace ResolveX.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        // 1. REGISTER

        // 2. LOGIN

        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginRequest loginuserdata)
        {
            LoginResponse? result =
                await _authService.LoginAsync(loginuserdata);

            if (result == null)
                return Unauthorized("Invalid email or password.");

            return Ok(result);
        }

        // 3. CHANGE PASSWORD

        [Authorize]
        [HttpPost("change-password")]
        public async Task<IActionResult> ChangePassword(
            ChangePasswordRequest request)
        {
            // Get logged-in user's ID from JWT.

            var userIdClaim =
                User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (!int.TryParse(userIdClaim, out int userId))
                return Unauthorized("Invalid user information.");

            bool result = await _authService.ChangePasswordAsync(
                userId,
                request);

            if (!result)
                return BadRequest(
                    "Password change failed. Check your current password and new password.");

            return Ok("Password changed successfully. Please login again.");
        }
    }
}
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
using ResolveX.DTOs.User;
using ResolveX.Services;

namespace ResolveX.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly IUserService _userService;

        public UserController(IUserService userService)
        {
            this._userService = userService;
        }

        // 1. GET USER PROFILE
        // User can view only their own profile.

        [Authorize]
        [HttpGet("{userId:int}/profile")]
        public async Task<IActionResult> GetUserProfile(int userId)
        {
            var userIdClaim =
                User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (!int.TryParse(userIdClaim, out int loggedInUserId))
            {
                return Unauthorized("Invalid user information.");
            }

            if (userId != loggedInUserId)
            {
                return Forbid();
            }

            var user = await _userService.GetUserProfileAsync(userId);

            if (user == null)
            {
                return NotFound("User not found.");
            }

            return Ok(user);
        }

        // 2. UPDATE USER PROFILE
        // User can update only their own profile.

        [Authorize]
        [HttpPut("{userId:int}/profile")]
        public async Task<IActionResult> UpdateUserProfile(
            int userId,
            UpdateUserProfileRequest request)
        {
            var userIdClaim =
                User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (!int.TryParse(userIdClaim, out int loggedInUserId))
            {
                return Unauthorized("Invalid user information.");
            }

            if (userId != loggedInUserId)
            {
                return Forbid();
            }

            bool result = await _userService.UpdateUserProfileAsync(
                userId,
                request);

            if (!result)
            {
                return NotFound("User not found.");
            }

            return Ok("User profile updated successfully.");
        }

        // 3. CREATE HR ACCOUNT
        // Only CompanyAdmin can create HR.

        [Authorize(Roles = "CompanyAdmin")]
        [HttpPost("create-hr")]
        public async Task<IActionResult> CreateHr(CreateHrRequest request)
        {
            var companyIdClaim = User.FindFirst("CompanyId")?.Value;
            var userIdClaim =
                User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (!int.TryParse(companyIdClaim, out int companyId) ||
                !int.TryParse(userIdClaim, out int userId))
            {
                return Unauthorized("Invalid user information.");
            }

            bool result = await _userService.CreateHrAsync(
                request,
                companyId,
                userId);

            if (!result)
            {
                return Conflict(
                    "HR account could not be created. Email may already exist or company is not eligible.");
            }

            return Ok("HR account created successfully.");
        }

        // 4. CREATE EMPLOYEE ACCOUNT
        // Only HR can create Employee.

        [Authorize(Roles = "HR")]
        [HttpPost("create-employee")]
        public async Task<IActionResult> CreateEmployee(
            CreateEmployeeRequest request)
        {
            var companyIdClaim = User.FindFirst("CompanyId")?.Value;
            var userIdClaim =
                User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (!int.TryParse(companyIdClaim, out int companyId) ||
                !int.TryParse(userIdClaim, out int userId))
            {
                return Unauthorized("Invalid user information.");
            }

            var result = await _userService.CreateEmployeeAsync(
                request, companyId, userId);

            if (result == null)
            {
                return Conflict("Employee account could not be created.");
            }

            return Ok(result);
        }

        // 5. CREATE TECHNICIAN ACCOUNT
        // Only HR can create Technician.

        [Authorize(Roles = "HR")]
        [HttpPost("create-technician")]
        public async Task<IActionResult> CreateTechnician(
            CreateTechnician request)
        {
            var companyIdClaim = User.FindFirst("CompanyId")?.Value;
            var userIdClaim =
                User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (!int.TryParse(companyIdClaim, out int companyId) ||
                !int.TryParse(userIdClaim, out int userId))
            {
                return Unauthorized("Invalid user information.");
            }

            var result = await _userService.CreateTechnicianAsync(
                request, companyId, userId);

            if (result == null)
            {
                return Conflict("Technician account could not be created.");
            }

            return Ok(result);
        }

        // 6. GET COMPANY USERS
        // CompanyAdmin and HR can view users according to their permissions.

        [Authorize(Roles = "CompanyAdmin,HR")]
        [HttpGet("company-users")]
        public async Task<IActionResult> GetCompanyUsers(
            [FromQuery] string? search)
        {
            var companyIdClaim = User.FindFirst("CompanyId")?.Value;

            if (!int.TryParse(companyIdClaim, out int companyId))
            {
                return Unauthorized("Invalid company information.");
            }

            string requesterRole =
                User.FindFirst(ClaimTypes.Role)?.Value ?? "";

            var users = await _userService.GetCompanyUsersAsync(
                companyId,
                requesterRole,
                search
            );

            return Ok(users);
        }
    }
}
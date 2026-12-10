using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ResolveX.DTOs.Company;
using ResolveX.Services;
using Microsoft.AspNetCore.Authorization;

namespace ResolveX.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CompanyController : ControllerBase
    {
        private readonly ICompanyService companyService;

        public CompanyController(ICompanyService companyService)
        {
            this.companyService = companyService;
        }

        [AllowAnonymous]
        [HttpPost("register")]

        public async Task<IActionResult> RegisterCompany(CompanyRegisterRequest request)
        {
           bool result = await companyService.RegisterCompanyAsync(request);

            if (!result)
            {
                return Conflict("A company with this email already exists.");
            }
            return Ok("Company registration successful. Waiting for Platform Admin approval.");

        }

        [Authorize(Roles = "PlatformAdmin")]
        [HttpPut("{companyId:int}/approval")]
        public async Task<IActionResult> UpdateCompanyApproval(int companyId,CompanyApprovalRequest request)
        {
            bool result = await companyService.UpdateCompanyApprovalAsync(companyId, request);

            if (!result)
            {
                return NotFound("Company not found.");
            }

            return Ok("Company approval status updated successfully.");
        }

        [Authorize(Roles = "PlatformAdmin")]
        [HttpGet("pending")]
        public async Task<IActionResult> GetPendingCompanies()
        {
            // Get all pending companies from CompanyService.
            var pendingCompanies = await companyService.GetPendingCompaniesAsync();

            // Return pending companies.
            return Ok(pendingCompanies);
        }

        [Authorize]
        [HttpGet("{companyId:int}/profile")]
        public async Task<IActionResult> GetCompanyProfile(int companyId)
        {
            // Step 1: Get CompanyId from logged-in user's JWT.
            var companyIdClaim = User.FindFirst("CompanyId")?.Value;

            // Step 2: Convert CompanyId string into integer.
            if (!int.TryParse(companyIdClaim, out int loggedInCompanyId))
            {
                return Forbid();
            }

            // Step 3: Check whether requested CompanyId matches JWT CompanyId.
            if (companyId != loggedInCompanyId)
            {
                return Forbid();
            }

            // Step 4: Get company profile from CompanyService.
            var company = await companyService.GetCompanyProfileAsync(companyId);

            // Step 5: Check whether company exists.
            if (company == null)
            {
                return NotFound("Company not found.");
            }

            // Step 6: Return company profile.
            return Ok(company);
        }

        [Authorize(Roles = "CompanyAdmin")]
        [HttpPut("{companyId:int}/profile")]
        public async Task<IActionResult> UpdateCompanyProfile(int companyId,UpdateCompanyProfileRequest request)
        {
            // Get CompanyId from the logged-in user's JWT token.
            var companyIdClaim = User.FindFirst("CompanyId")?.Value;

            // Check whether CompanyId exists and is valid.
            if (!int.TryParse(companyIdClaim, out int loggedInCompanyId))
            {
                return Forbid();
            }

            // Make sure the URL CompanyId matches the JWT CompanyId.
            if (companyId != loggedInCompanyId)
            {
                return Forbid();
            }

            bool result = await companyService.UpdateCompanyProfileAsync(
                companyId, request);

            if (!result)
            {
                return NotFound("Company not found.");
            }

            return Ok("Company profile updated successfully.");
        }

        [Authorize(Roles = "CompanyAdmin")]
        [HttpGet("{companyId:int}/memberships")]
        public async Task<IActionResult> GetCompanyMembershipsAsync(int companyId)
        {
            // Step 1: Get CompanyId from JWT.
            var companyIdClaim = User.FindFirst("CompanyId")?.Value;

            // Step 2: Convert CompanyId into integer.
            if (!int.TryParse(companyIdClaim, out int loggedInCompanyId))
            {
                return Forbid();
            }

            // Step 3: Verify company ownership.
            if (companyId != loggedInCompanyId)
            {
                return Forbid();
            }

            // Step 4: Get company memberships.
            var memberships = await companyService.GetCompanyMembershipsAsync(companyId);

            if (memberships == null || memberships.Count == 0)
            {
                return NotFound("No company memberships found.");
            }

            return Ok(memberships);
        }
    }
}

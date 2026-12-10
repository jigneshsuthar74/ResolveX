
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
using ResolveX.DTOs.SLA;
using ResolveX.Services;

namespace ResolveX.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class SlaPolicyController : ControllerBase
    {
        private readonly ISlaPolicyService slaPolicyService;

        public SlaPolicyController(ISlaPolicyService slaPolicyService)
        {
            this.slaPolicyService = slaPolicyService;
        }

        // Get CompanyId from JWT
        private int GetCompanyId()
        {
            var companyId = User.FindFirst("CompanyId")?.Value;

            return int.TryParse(companyId, out int id) ? id : 0;
        }

        // Only CompanyAdmin can manage SLA policies
        [HttpPost("create")]
        [Authorize(Roles = "CompanyAdmin")]
        public async Task<IActionResult> CreateSlaPolicy(
            CreateSlaPolicyRequest request)
        {
            if (request.CompanyId != GetCompanyId())
            {
                return Forbid();
            }

            var result = await slaPolicyService
                .CreateSlaPolicyAsync(request);

            if (!result)
            {
                return BadRequest("Company not found.");
            }

            return Ok("SLA Policy created successfully.");
        }

        // All company roles can view their company's SLA policies
        [HttpGet("company/{companyId:int}")]
        [Authorize(Roles = "CompanyAdmin,HR,Employee,Technician")]
        public async Task<IActionResult> GetAllSlaPolicies(int companyId)
        {
            if (companyId != GetCompanyId())
            {
                return Forbid();
            }

            var policies = await slaPolicyService
                .GetAllSlaPoliciesAsync(companyId);

            if (policies.Count == 0)
            {
                return NotFound(
                    "No SLA policies found for this company.");
            }

            return Ok(policies);
        }

        // All company roles can view an individual policy
        [HttpGet("{slaPolicyId:int}")]
        [Authorize(Roles = "CompanyAdmin,HR,Employee,Technician")]
        public async Task<IActionResult> GetSlaPolicyById(int slaPolicyId)
        {
            var policy = await slaPolicyService
                .GetSlaPolicyByIdAsync(slaPolicyId);

            if (policy == null)
            {
                return NotFound("SLA Policy not found.");
            }

            if (policy.CompanyId != GetCompanyId())
            {
                return NotFound("SLA Policy not found.");
            }

            return Ok(policy);
        }

        // Only CompanyAdmin can update
        [HttpPut("{slaPolicyId:int}")]
        [Authorize(Roles = "CompanyAdmin")]
        public async Task<IActionResult> UpdateSlaPolicy(
            int slaPolicyId,
            UpdateSlaPolicyRequest request)
        {
            var policy = await slaPolicyService
                .GetSlaPolicyByIdAsync(slaPolicyId);

            if (policy == null || policy.CompanyId != GetCompanyId())
            {
                return NotFound("SLA Policy not found.");
            }

            var result = await slaPolicyService
                .UpdateSlaPolicyAsync(slaPolicyId, request);

            if (!result)
            {
                return NotFound("SLA Policy not found.");
            }

            return Ok("SLA Policy updated successfully.");
        }

        [HttpPut("{slaPolicyId:int}/status")]
        [Authorize(Roles = "CompanyAdmin")]
        public async Task<IActionResult> UpdateSlaPolicyStatus(
     int slaPolicyId,
     UpdateSlaPolicyStatusRequest request)
        {
            var policy = await slaPolicyService
                .GetSlaPolicyByIdAsync(slaPolicyId);

            if (policy == null || policy.CompanyId != GetCompanyId())
            {
                return NotFound("SLA Policy not found.");
            }

            var result = await slaPolicyService.UpdateSlaPolicyStatusAsync(
                slaPolicyId,
                request.IsActive);

            if (!result)
            {
                return NotFound("SLA Policy not found.");
            }

            return Ok(request.IsActive
                ? "SLA Policy activated successfully."
                : "SLA Policy deactivated successfully.");
        }
    }
}
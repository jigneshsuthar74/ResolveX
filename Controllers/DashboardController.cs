
using Microsoft.AspNetCore.Mvc;
using ResolveX.Services;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

namespace ResolveX.Controllers
{
    [Authorize(Roles = "CompanyAdmin")]
    [Route("api/[controller]")]
    [ApiController]
    public class DashboardController : ControllerBase
    {
        private readonly IDashboardService dashboardService;

        public DashboardController(IDashboardService dashboardService)
        {
            this.dashboardService = dashboardService;
        }

        // Validate requested company against JWT CompanyId.
        private bool HasCompanyAccess(int companyId)
        {
            var companyIdClaim = User.FindFirst("CompanyId")?.Value;

            if (string.IsNullOrEmpty(companyIdClaim))
                return false;

            return int.TryParse(companyIdClaim, out int tokenCompanyId)
                   && tokenCompanyId == companyId;
        }

        [HttpGet("company/{companyId}")]
        public async Task<IActionResult> GetDashboardSummary(int companyId)
        {
            if (!HasCompanyAccess(companyId))
                return Forbid();

            var result = await dashboardService
                .GetDashboardSummaryAsync(companyId);

            return Ok(result);
        }

        [HttpGet("company/{companyId}/ticket-status-report")]
        public async Task<IActionResult> GetTicketStatusReport(int companyId)
        {
            if (!HasCompanyAccess(companyId))
                return Forbid();

            var result = await dashboardService
                .GetTicketStatusReportAsync(companyId);

            return Ok(result);
        }

        [HttpGet("company/{companyId}/agent-workload")]
        public async Task<IActionResult> GetAgentWorkload(int companyId)
        {
            if (!HasCompanyAccess(companyId))
                return Forbid();

            var result = await dashboardService
                .GetAgentWorkloadAsync(companyId);

            return Ok(result);
        }

        [HttpGet("company/{companyId}/ticket-priority-report")]
        public async Task<IActionResult> GetTicketPriorityReport(int companyId)
        {
            if (!HasCompanyAccess(companyId))
                return Forbid();

            var result = await dashboardService
                .GetTicketPriorityReportAsync(companyId);

            return Ok(result);
        }
    }
}
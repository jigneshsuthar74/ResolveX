using ResolveX.Data;
using ResolveX.DTOs.Dashboard;
using Microsoft.EntityFrameworkCore;

namespace ResolveX.Services
{
    public class DashboardService : IDashboardService
    {
        private readonly ResolveXDbContext context;
        public DashboardService(ResolveXDbContext context)
        {
             this.context = context;

        }
        public async Task<DashboardSummaryResponse> GetDashboardSummaryAsync(int companyId)
        {
            // Step 1: Get all tickets of this company.
            var tickets = context.Tickets
                .Where(t => t.CompanyId == companyId);

            // Step 2: Prepare dashboard response.
            var response = new DashboardSummaryResponse();

            // Step 3: Calculate total tickets.
            response.TotalTickets = await tickets.CountAsync();

            // Step 4: Count tickets by status.
            response.OpenTickets = await tickets.CountAsync(
                t => t.Status == "Open");

            response.InProgressTickets = await tickets.CountAsync(
                t => t.Status == "InProgress");

            response.OnHoldTickets = await tickets.CountAsync(
                t => t.Status == "OnHold");

            response.ResolvedTickets = await tickets.CountAsync(
                t => t.Status == "Resolved");

            response.ClosedTickets = await tickets.CountAsync(
                t => t.Status == "Closed");

            // Step 5: Calculate SLA breached tickets.
            DateTime currentTime = DateTime.UtcNow;

            response.SlaBreachedTickets = await tickets.CountAsync(t =>
                (
                    t.ResponseDueAt != null &&
                    (
                        (t.FirstRespondedAt != null &&
                         t.FirstRespondedAt > t.ResponseDueAt) ||
                        (t.FirstRespondedAt == null &&
                         currentTime > t.ResponseDueAt)
                    )
                )
                ||
                (
                    t.ResolutionDueAt != null &&
                    (
                        (t.ResolvedAt != null &&
                         t.ResolvedAt > t.ResolutionDueAt) ||
                        (t.ResolvedAt == null &&
                         currentTime > t.ResolutionDueAt)
                    )
                ));

            return response;
        }
        public async Task<List<TicketStatusReportResponse>> GetTicketStatusReportAsync(int companyId)
        {
            // Step 1: Get tickets belonging to this company.
            var tickets = context.Tickets
                .Where(t => t.CompanyId == companyId);

            // Step 2: Group tickets by status and count them.
            var report = await tickets
                .GroupBy(t => t.Status)
                .Select(g => new TicketStatusReportResponse
                {
                    Status = g.Key,
                    TicketCount = g.Count()
                })
                .ToListAsync();

            // Step 3: Return the report.
            return report;
        }
        public async Task<List<AgentWorkloadResponse>> GetAgentWorkloadAsync(int companyId)
        {
            // Step 1: Find active Agents of this company.
            var agents = await context.CompanyMemberships
                .Where(m =>
                    m.CompanyId == companyId &&
                    m.Role == "Agent" &&
                    m.IsActive == true &&
                    m.User.IsActive == true)
                .ToListAsync();

            // Step 2: Create an empty report list.
            var report = new List<AgentWorkloadResponse>();

            // Step 3: Check each Agent's workload.
            foreach (var agent in agents)
            {
                // Count the Agent's active tickets.
                int activeTicketCount = await context.Tickets
                    .CountAsync(t =>
                        t.AssignedAgentId == agent.UserId &&
                        t.CompanyId == companyId &&
                        (t.Status == "Open" ||
                         t.Status == "InProgress" ||
                         t.Status == "OnHold"));

                // Step 4: Create the Agent workload response.
                var workload = new AgentWorkloadResponse
                {
                    AgentId = agent.UserId,
                    AgentName = agent.User.FullName,
                    ActiveTicketCount = activeTicketCount
                };

                // Step 5: Add the result to the report.
                report.Add(workload);
            }

            // Step 6: Return the report.
            return report;
        }
        public async Task<List<TicketPriorityReportResponse>> GetTicketPriorityReportAsync(int companyId)
        {
            // Step 1: Get tickets belonging to this company.
            var tickets = context.Tickets
                .Where(t => t.CompanyId == companyId);

            // Step 2: Group tickets by priority and count them.
            var report = await tickets
                .GroupBy(t => t.Priority)
                .Select(g => new TicketPriorityReportResponse
                {
                    Priority = g.Key,
                    TicketCount = g.Count()
                })
                .ToListAsync();

            // Step 3: Return the report.
            return report;
        }
    }
}

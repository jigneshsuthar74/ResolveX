using ResolveX.DTOs.Dashboard;

namespace ResolveX.Services
{
    public interface IDashboardService
    {
        Task<DashboardSummaryResponse> GetDashboardSummaryAsync(int companyId);
        Task<List<TicketStatusReportResponse>> GetTicketStatusReportAsync(int companyId);
        Task<List<AgentWorkloadResponse>> GetAgentWorkloadAsync(int companyId);
        Task<List<TicketPriorityReportResponse>> GetTicketPriorityReportAsync(int companyId);
    }
}

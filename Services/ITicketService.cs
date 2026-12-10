using ResolveX.DTOs.Ticket;

namespace ResolveX.Services
{
    public interface ITicketService
    {
        // Create ticket
        Task<bool> CreateTicketAsync(CreateTicketRequest request,int companyId,int createdByUserId);

        // Get ticket by ID
        Task<TicketDetailsResponse?> GetTicketByIdAsync( int ticketId,int companyId, int userId,string role);

        // Get all tickets
        Task<List<TicketListResponse>> GetAllTicketsAsync(int companyId,int userId,string role);

        // Update ticket
        Task<bool> UpdateTicketAsync(int ticketId,UpdateTicketRequest request, int companyId, int userId,string role);

        // Change ticket status
        Task<bool> ChangeTicketStatusAsync(int ticketId,ChangeTicketStatusRequest request,int companyId,int userId);

        // Get ticket status history
        Task<List<TicketStatusHistoryResponse>> GetTicketStatusHistoryAsync( int ticketId,int companyId, int userId,string role);

        // Add ticket comment
        Task<bool> AddTicketCommentAsync(int ticketId, AddTicketCommentRequest request,int companyId, int userId);

        // Assign ticket to agent
        Task<bool> AssignTicketToAgentAsync(int ticketId,AssignTicketRequest request,int companyId, int assignedByUserId);

        // Get SLA breached tickets
        Task<List<TicketDetailsResponse>> GetSlaBreachedTicketsAsync(int companyId);

        // Smart assignment
        Task<bool> SmartAssignTicketAsync(int ticketId,SmartAssignTicketRequest request,int companyId,int assignedByUserId);

        // Get all comments of a ticket
        Task<List<TicketCommentResponse>?> GetTicketCommentsAsync(
            int ticketId,
            int companyId,
            int userId,
            string role);
    }
}
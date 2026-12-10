namespace ResolveX.DTOs.Ticket
{
    public class TicketListResponse
    {
        public int TicketId { get; set; }

        public string Title { get; set; } = string.Empty;

        public string Priority { get; set; } = string.Empty;

        public string Status { get; set; } = string.Empty;



        public int CreatedByUserId { get; set; }

        public int? AssignedAgentId { get; set; }

        public DateTime CreatedAt { get; set; }
    }
}

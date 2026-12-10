namespace ResolveX.DTOs.Ticket
{
    public class TicketDetailsResponse
    {
        public int TicketId { get; set; }

        public int CompanyId { get; set; }

        public int CreatedByUserId { get; set; }


        public string Title { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        public string Priority { get; set; } = string.Empty;

        public string Status { get; set; } = string.Empty;

        public int? AssignedAgentId { get; set; }

        public DateTime CreatedAt { get; set; }

        public DateTime? UpdatedAt { get; set; }

        public DateTime? ResolvedAt { get; set; }

        public DateTime? ClosedAt { get; set; }

        // SLA Tracking Information

        public DateTime? ResponseDueAt { get; set; }

        public DateTime? FirstRespondedAt { get; set; }

        public DateTime? ResolutionDueAt { get; set; }

        // SLA Performance Status

        public string ResponseSlaStatus { get; set; } = string.Empty;

        public string ResolutionSlaStatus { get; set; } = string.Empty;
    }
}
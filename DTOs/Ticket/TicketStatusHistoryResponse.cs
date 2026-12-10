namespace ResolveX.DTOs.Ticket
{
    public class TicketStatusHistoryResponse
    {
        public long HistoryId { get; set; }

        public int TicketId { get; set; }

        public int? ChangedByUserId { get; set; }

        public string? OldStatus { get; set; }

        public string NewStatus { get; set; } = string.Empty;

        public string? Remarks { get; set; }

        public DateTime ChangedAt { get; set; }
    }
}

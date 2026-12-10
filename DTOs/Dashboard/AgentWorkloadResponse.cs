namespace ResolveX.DTOs.Dashboard
{
    public class AgentWorkloadResponse
    {
        public int AgentId { get; set; }

        public string AgentName { get; set; } = string.Empty;

        public int ActiveTicketCount { get; set; }
    }
}

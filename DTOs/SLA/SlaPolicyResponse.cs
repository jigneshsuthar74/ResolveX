namespace ResolveX.DTOs.SLA
{
    public class SlaPolicyResponse
    {
        public int SlaPolicyId { get; set; }

        public int CompanyId { get; set; }

        public string PolicyName { get; set; } = string.Empty;

        public string Priority { get; set; } = string.Empty;

        public int ResponseTargetMinutes { get; set; }

        public int ResolutionTargetMinutes { get; set; }

        public bool IsActive { get; set; }

        public DateTime CreatedAt { get; set; }
    }
}

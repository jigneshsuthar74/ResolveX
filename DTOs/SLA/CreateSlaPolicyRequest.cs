using System.ComponentModel.DataAnnotations;

namespace ResolveX.DTOs.SLA
{
    public class CreateSlaPolicyRequest
    {
        [Required]
        public int CompanyId { get; set; }

        [Required]
        [StringLength(100)]
        public string PolicyName { get; set; } = string.Empty;

        [Required]
        public string Priority { get; set; } = string.Empty;

        [Required]
        [Range(1, 1440)]
        public int ResponseTargetMinutes { get; set; }

        [Required]
        [Range(1, 10080)]
        public int ResolutionTargetMinutes { get; set; }
    }
}

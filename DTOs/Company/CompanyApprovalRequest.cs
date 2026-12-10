using System.ComponentModel.DataAnnotations;

namespace ResolveX.DTOs.Company
{
    public class CompanyApprovalRequest
    {
        [Required]
        [RegularExpression(
           "^(Approved|Rejected)$",
           ErrorMessage = "Approval status must be Approved or Rejected."
       )]
        public string ApprovalStatus { get; set; } = string.Empty;
    }
}

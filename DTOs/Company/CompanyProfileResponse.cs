namespace ResolveX.DTOs.Company
{
    public class CompanyProfileResponse
    {
       
            public int CompanyId { get; set; }

            public string CompanyName { get; set; } = string.Empty;

            public string CompanyCode { get; set; } = string.Empty;

            public string CompanyType { get; set; } = string.Empty;

            public string CompanyEmail { get; set; } = string.Empty;

            public string? Phone { get; set; }

            public string? Website { get; set; }

            public string? Address { get; set; }

            public string City { get; set; } = string.Empty;

            public string State { get; set; } = string.Empty;

            public string Country { get; set; } = string.Empty;

            public string PostalCode { get; set; } = string.Empty;

            public string ApprovalStatus { get; set; } = string.Empty;

            public DateTime CreatedAt { get; set; }
        }
    }



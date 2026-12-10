using System.ComponentModel.DataAnnotations;

namespace ResolveX.DTOs.Company
{
    public class UpdateCompanyProfileRequest
    {
        [Required]
        [StringLength(150)]
        public string CompanyName { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        public string CompanyType { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        [StringLength(256)]
        public string CompanyEmail { get; set; } = string.Empty;

        [Phone]
        [StringLength(20)]
        public string? Phone { get; set; }

        [Url]
        [StringLength(200)]
        public string? Website { get; set; }

        [StringLength(500)]
        public string? Address { get; set; }

        [Required]
        [StringLength(100)]
        public string City { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string State { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string Country { get; set; } = string.Empty;

        [Required]
        [StringLength(20)]
        public string PostalCode { get; set; } = string.Empty;
    }
}

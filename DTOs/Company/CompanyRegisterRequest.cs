using System.ComponentModel.DataAnnotations;

namespace ResolveX.DTOs.Company
{
    public class CompanyRegisterRequest
    {
        [Required]
        [StringLength(100)]
        public string AdminFullName { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        [StringLength(256)]
        public string AdminEmail { get; set; } = string.Empty;

        [Required]
        [MinLength(8)]
        [StringLength(100)]
        public string AdminPassword { get; set; } = string.Empty;
        [Required]
        [StringLength(150)]
        public string CompanyName { get; set; } = string.Empty;

        [Required]
        //[RegularExpression(
        //    "^(IT|Financial Services|Healthcare|Manufacturing|Education|Retail|Other)$",
        //    ErrorMessage = "Invalid company type."
        //)]
        public string CompanyType { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        [StringLength(150)]
        public string CompanyEmail { get; set; } = string.Empty;

        [Required]
        [Phone]
        [StringLength(20)]
        public string Phone { get; set; } = string.Empty;

        [Url]
        [StringLength(200)]
        public string? Website { get; set; }

        [StringLength(300)]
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

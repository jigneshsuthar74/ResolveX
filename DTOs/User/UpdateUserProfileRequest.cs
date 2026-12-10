using System.ComponentModel.DataAnnotations;

namespace ResolveX.DTOs.User
{
    public class UpdateUserProfileRequest
    {
        [Required]
        [StringLength(100)]
        public string FullName { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        [StringLength(256)]
        public string Email { get; set; } = string.Empty;

        [StringLength(500)]
        public string? ProfileImagePath { get; set; }
    }
}

using Microsoft.EntityFrameworkCore;
using ResolveX.Data;
using ResolveX.DTOs.Auth;
using ResolveX.Models;

namespace ResolveX.Services
{
    public class AuthService : IAuthService
    {
        private readonly ResolveXDbContext _context;
        private readonly IPasswordService _passwordService;
        private readonly IJwtTokenService jwtTokenService;
        private readonly IConfiguration configuration;

        public AuthService(
            ResolveXDbContext context,
            IPasswordService passwordService,
            IJwtTokenService jwtTokenService,
            IConfiguration configuration)
        {
            _context = context;
            _passwordService = passwordService;
            this.jwtTokenService = jwtTokenService;
            this.configuration = configuration;
        }

        // 1. REGISTER

        // 2. LOGIN

        public async Task<LoginResponse?> LoginAsync(LoginRequest userdata)
        {
            var loginuser = await _context.Users
                .FirstOrDefaultAsync(u => u.Email == userdata.Email);

            if (loginuser == null || !loginuser.IsActive)
                return null;

            bool isPasswordValid = _passwordService.VerifyPassword(
                loginuser,
                userdata.Password);

            if (!isPasswordValid)
                return null;

            CompanyMembership? membership = null;

            // PlatformAdmin does not require company membership.

            if (!loginuser.IsSoftwareAdmin)
            {
                membership = await _context.CompanyMemberships
                    .FirstOrDefaultAsync(m =>
                        m.UserId == loginuser.UserId &&
                        m.IsActive &&
                        m.Company.IsApproved &&
                        m.Company.IsActive &&
                        m.Company.ApprovalStatus == "Approved");

                if (membership == null)
                    return null;
            }

            string token = jwtTokenService.GenerateToken(
                loginuser,
                membership);

            int expiryMinutes = Convert.ToInt32(
                configuration["Jwt:ExpiryMinutes"]);

            DateTime expiresAt = DateTime.UtcNow.AddMinutes(expiryMinutes);

            return new LoginResponse
            {
                Token = token,
                ExpiresAt = expiresAt,
                MustChangePassword = loginuser.MustChangePassword
            };
        }

        // 3. CHANGE PASSWORD

        public async Task<bool> ChangePasswordAsync(
            int userId,
            ChangePasswordRequest request)
        {
            // Find logged-in user.

            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.UserId == userId);

            if (user == null || !user.IsActive)
                return false;

            // Verify current password.

            bool isCurrentPasswordValid =
                _passwordService.VerifyPassword(
                    user,
                    request.CurrentPassword);

            if (!isCurrentPasswordValid)
                return false;

            // Prevent using the same password again.

            if (request.CurrentPassword == request.NewPassword)
                return false;

            // Hash the new password.

            user.PasswordHash = _passwordService.HashPassword(
                user,
                request.NewPassword);

            // User no longer needs to change temporary password.

            user.MustChangePassword = false;

            user.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            return true;
        }
    }
}
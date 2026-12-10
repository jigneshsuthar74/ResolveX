using Microsoft.IdentityModel.Tokens;
using ResolveX.Models;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace ResolveX.Services
{
    public class JwtTokenService : IJwtTokenService
    {
        private readonly IConfiguration configuration;

        public JwtTokenService(IConfiguration configuration)
        {
            this.configuration = configuration;
        }

        public string GenerateToken(
            User authenticatedUser,
            CompanyMembership? membership)
        {
            string issuer = configuration["Jwt:Issuer"]!;
            string audience = configuration["Jwt:Audience"]!;
            string secretKey = configuration["Jwt:Key"]!;

            int expiryMinutes = Convert.ToInt32(
                configuration["Jwt:ExpiryMinutes"]
            );

            byte[] keyBytes = Convert.FromBase64String(secretKey);

            var securityKey = new SymmetricSecurityKey(keyBytes);

            var credentials = new SigningCredentials(
                securityKey,
                SecurityAlgorithms.HmacSha256
            );

            var claims = new List<Claim>
            {
                new Claim(
                    ClaimTypes.NameIdentifier,
                    authenticatedUser.UserId.ToString()
                ),

                new Claim(
                    ClaimTypes.Name,
                    authenticatedUser.FullName
                ),

                new Claim(
                    ClaimTypes.Email,
                    authenticatedUser.Email
                ),

                new Claim(
                    "MustChangePassword",
                    authenticatedUser.MustChangePassword.ToString().ToLowerInvariant()
                )
            };

            if (authenticatedUser.IsSoftwareAdmin)
            {
                claims.Add(
                    new Claim(ClaimTypes.Role, "PlatformAdmin")
                );
            }
            else if (membership != null)
            {
                claims.Add(
                    new Claim("CompanyId", membership.CompanyId.ToString())
                );

                claims.Add(
                    new Claim(ClaimTypes.Role, membership.Role)
                );
            }
            else
            {
                throw new InvalidOperationException(
                    "Company membership is required."
                );
            }

            var token = new JwtSecurityToken(
                issuer: issuer,
                audience: audience,
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(expiryMinutes),
                signingCredentials: credentials
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
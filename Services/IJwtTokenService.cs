using ResolveX.Models;

namespace ResolveX.Services
{
    public interface IJwtTokenService
    {
        string GenerateToken(User authenticatedUser,CompanyMembership? membership);
    }
}

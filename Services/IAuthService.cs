using ResolveX.DTOs.Auth;

namespace ResolveX.Services
{
    public interface IAuthService
    {
      

        Task<LoginResponse?> LoginAsync(LoginRequest userdata);

        Task<bool> ChangePasswordAsync(
            int userId,
            ChangePasswordRequest request);
    }
}
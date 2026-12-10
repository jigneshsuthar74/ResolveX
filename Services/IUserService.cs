using ResolveX.DTOs.User;

namespace ResolveX.Services
{
    public interface IUserService
    {
        Task<UserProfileResponse?> GetUserProfileAsync(int userId);

        Task<bool> UpdateUserProfileAsync(
            int userId,
            UpdateUserProfileRequest request);

        Task<bool> CreateHrAsync(
            CreateHrRequest request,
            int companyId,
            int createdByUserId);

        Task<CreateUserResponse?> CreateEmployeeAsync(
            CreateEmployeeRequest request,
            int companyId,
            int createdByUserId);

        Task<CreateUserResponse?> CreateTechnicianAsync(
            CreateTechnician request,
            int companyId,
            int createdByUserId);

        Task<List<CompanyUserResponse>> GetCompanyUsersAsync(
           int companyId,
           string requesterRole,
           string? search);
    }
}
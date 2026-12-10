using ResolveX.DTOs.Company;

namespace ResolveX.Services
{
    public interface ICompanyService
    {
        Task<bool> RegisterCompanyAsync(CompanyRegisterRequest request);
        Task<bool> UpdateCompanyApprovalAsync(int companyId,CompanyApprovalRequest request);
        Task<List<PendingCompanyResponse>> GetPendingCompaniesAsync();
        Task<CompanyProfileResponse?> GetCompanyProfileAsync(int companyId);
        Task<bool> UpdateCompanyProfileAsync(int companyId,UpdateCompanyProfileRequest request);
        Task<List<CompanyMembershipResponse>> GetCompanyMembershipsAsync(int companyId);
    }
}

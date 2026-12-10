using ResolveX.DTOs.SLA;

namespace ResolveX.Services
{
    public interface ISlaPolicyService
    {
        Task<bool> CreateSlaPolicyAsync(CreateSlaPolicyRequest request);

        Task<List<SlaPolicyResponse>> GetAllSlaPoliciesAsync(int companyId);

        Task<SlaPolicyResponse?> GetSlaPolicyByIdAsync(int slaPolicyId);

        Task<bool> UpdateSlaPolicyAsync(int slaPolicyId, UpdateSlaPolicyRequest request);

        Task<bool> UpdateSlaPolicyStatusAsync(int slaPolicyId, bool isActive);
    }
}
using Microsoft.EntityFrameworkCore;
using ResolveX.Data;
using ResolveX.DTOs.SLA;
using ResolveX.Models;

namespace ResolveX.Services
{
    public class SlaPolicyService : ISlaPolicyService
    {
        private readonly ResolveXDbContext context;

        public SlaPolicyService(ResolveXDbContext context)
        {
            this.context = context;
        }

        public async Task<bool> CreateSlaPolicyAsync(CreateSlaPolicyRequest request)
        {
            var companyExists = await context.Companies
                .AnyAsync(c => c.CompanyId == request.CompanyId);

            if (!companyExists)
            {
                return false;
            }

            var slaPolicy = new SlaPolicy
            {
                CompanyId = request.CompanyId,
                PolicyName = request.PolicyName,
                Priority = request.Priority,
                ResponseTargetMinutes = request.ResponseTargetMinutes,
                ResolutionTargetMinutes = request.ResolutionTargetMinutes,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            };

            context.SlaPolicies.Add(slaPolicy);

            await context.SaveChangesAsync();

            return true;
        }

        public async Task<List<SlaPolicyResponse>> GetAllSlaPoliciesAsync(int companyId)
        {
            var policies = await context.SlaPolicies
                .Where(s => s.CompanyId == companyId)
                .Select(s => new SlaPolicyResponse
                {
                    SlaPolicyId = s.SlaPolicyId,
                    CompanyId = s.CompanyId,
                    PolicyName = s.PolicyName,
                    Priority = s.Priority,
                    ResponseTargetMinutes = s.ResponseTargetMinutes,
                    ResolutionTargetMinutes = s.ResolutionTargetMinutes,
                    IsActive = s.IsActive,
                    CreatedAt = s.CreatedAt
                })
                .OrderByDescending(s => s.CreatedAt)
                .ToListAsync();

            return policies;
        }

        public async Task<SlaPolicyResponse?> GetSlaPolicyByIdAsync(int slaPolicyId)
        {
            var policy = await context.SlaPolicies
                .Where(s => s.SlaPolicyId == slaPolicyId)
                .Select(s => new SlaPolicyResponse
                {
                    SlaPolicyId = s.SlaPolicyId,
                    CompanyId = s.CompanyId,
                    PolicyName = s.PolicyName,
                    Priority = s.Priority,
                    ResponseTargetMinutes = s.ResponseTargetMinutes,
                    ResolutionTargetMinutes = s.ResolutionTargetMinutes,
                    IsActive = s.IsActive,
                    CreatedAt = s.CreatedAt
                })
                .FirstOrDefaultAsync();

            return policy;
        }

        public async Task<bool> UpdateSlaPolicyAsync(
            int slaPolicyId,
            UpdateSlaPolicyRequest request)
        {
            var policy = await context.SlaPolicies
                .FirstOrDefaultAsync(s => s.SlaPolicyId == slaPolicyId);

            if (policy == null)
            {
                return false;
            }

            policy.PolicyName = request.PolicyName;
            policy.Priority = request.Priority;
            policy.ResponseTargetMinutes = request.ResponseTargetMinutes;
            policy.ResolutionTargetMinutes = request.ResolutionTargetMinutes;

            await context.SaveChangesAsync();

            return true;
        }

        public async Task<bool> UpdateSlaPolicyStatusAsync(
            int slaPolicyId,
            bool isActive)
        {
            var policy = await context.SlaPolicies
                .FirstOrDefaultAsync(s => s.SlaPolicyId == slaPolicyId);

            if (policy == null)
            {
                return false;
            }

            policy.IsActive = isActive;

            await context.SaveChangesAsync();

            return true;
        }
    }
}
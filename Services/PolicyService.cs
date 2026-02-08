using CapstoneProject.Entities;
using CapstoneProject.Dtos;
using Microsoft.AspNetCore.Http.HttpResults;
namespace CapstoneProject.Services
{
    public class PolicyService: IPolicyService
    {
        private readonly Repositories.IPolicyRepository policyRepository;
        public PolicyService(Repositories.IPolicyRepository _policyRepository)
        {
            this.policyRepository = _policyRepository;
        }

         // Helper method to map Entity to DTO
        private PolicyDto MapToDto(PolicyEntity policy)
        {
            return new PolicyDto
            {
                Id = policy.Id,
                Name = policy.Name,
                Description = policy.Description,
                PremiumAmount = policy.PremiumAmount,
                IsActive = policy.IsActive,
                CreatedAt = policy.CreatedAt,
                UpdatedAt = policy.UpdatedAt
            };
        }

        public async Task<IEnumerable<PolicyDto>> GetPolicies()
        {
            var policies = await this.policyRepository.GetPolicies();
            return policies.Select(p => MapToDto(p));
        }
        
        public async Task<PolicyDto?> GetPolicyById(int id)
        {
            var policy = await this.policyRepository.GetPolicyById(id);
            return policy != null ? MapToDto(policy) : null;
        }
        
        public async Task<IEnumerable<PolicyDto>> SearchPolicies(int minAmount, int maxAmount)
        {
            var policies = await this.policyRepository.SearchPolicies(minAmount, maxAmount);
            return policies.Select(p => MapToDto(p));
        }

        public async Task<IEnumerable<PolicyDto>> GetPoliciesByStatus(bool isActive)
        {
            var policies = await this.policyRepository.GetPoliciesByStatus(isActive);
            return policies.Select(p => MapToDto(p));
        }

        public async Task<PolicyDto> CreatePolicy(CreatePolicyDto createPolicyDto)
        {
            var policy = new PolicyEntity
            {
                Name = createPolicyDto.Name,
                Description = createPolicyDto.Description,
                PremiumAmount = createPolicyDto.PremiumAmount,
                IsActive = createPolicyDto.IsActive,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            var isCreated = await this.policyRepository.CreatePolicy(policy);
            if (!isCreated)
            {
                throw new InvalidOperationException("Failed to create policy");
            }
            
            return MapToDto(policy);
        }

        public async Task<PolicyDto> UpdatePolicy(int id, UpdatePolicyDto updatePolicyDto)
        {
            var existingPolicy = await this.policyRepository.GetPolicyById(id);
            if (existingPolicy == null)
                throw new KeyNotFoundException($"Policy with id {id} not found");

            existingPolicy.Name = updatePolicyDto.Name ?? existingPolicy.Name;
            existingPolicy.Description = updatePolicyDto.Description ?? existingPolicy.Description;
            existingPolicy.PremiumAmount = updatePolicyDto.PremiumAmount;
            existingPolicy.IsActive = updatePolicyDto.IsActive;
            existingPolicy.UpdatedAt = DateTime.UtcNow;
            await this.policyRepository.UpdatePolicy(existingPolicy);
            return MapToDto(existingPolicy);
        }
    }
}
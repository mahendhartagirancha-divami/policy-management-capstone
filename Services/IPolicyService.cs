using CapstoneProject.Dtos;
namespace CapstoneProject.Services;
public interface IPolicyService
{
    Task<IEnumerable<PolicyDto>> GetPolicies();
    Task<PolicyDto?> GetPolicyById(int id);
    Task<IEnumerable<PolicyDto>> SearchPolicies(int minAmount, int maxAmount);
    Task<IEnumerable<PolicyDto>> GetPoliciesByStatus(bool isActive);
    Task<PolicyDto> CreatePolicy(CreatePolicyDto createPolicyDto);
    Task<PolicyDto?> UpdatePolicy(int id, UpdatePolicyDto updatePolicyDto);
}
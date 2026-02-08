using CapstoneProject.Entities;
namespace CapstoneProject.Repositories
{
    public interface IPolicyRepository
    {
        public Task<IEnumerable<PolicyEntity>> GetPolicies();
        public Task<PolicyEntity?> GetPolicyById(int id);
        public Task<IEnumerable<PolicyEntity>> SearchPolicies(int minAmount, int maxAmount);
        public Task<IEnumerable<PolicyEntity>> GetPoliciesByStatus(bool isActive);
        public Task<bool> CreatePolicy(PolicyEntity policy);
        public Task<bool> UpdatePolicy(PolicyEntity policy);
    }
}
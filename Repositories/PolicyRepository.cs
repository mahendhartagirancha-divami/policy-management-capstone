using CapstoneProject.Entities;
using Microsoft.EntityFrameworkCore;
namespace CapstoneProject.Repositories
{
    public class PolicyRepository: IPolicyRepository
    {
        private readonly Data.CapstoneDbContext dbContext;
        public PolicyRepository(Data.CapstoneDbContext _dbContext)
        {
            this.dbContext = _dbContext;
        }
        public async Task<IEnumerable<PolicyEntity>> GetPolicies()
        {
            return await this.dbContext.Policies.ToListAsync();
        }
        public async Task<PolicyEntity?> GetPolicyById(int id)
        {
            var policy=await this.dbContext.Policies.FirstOrDefaultAsync(p => p.Id == id);
            return policy;
        }
        public async Task<IEnumerable<PolicyEntity>> SearchPolicies(int minAmount, int maxAmount)
        {
            return await this.dbContext.Policies.Where(p => p.PremiumAmount >= minAmount && p.PremiumAmount <= maxAmount).ToListAsync();
        }

        public async Task<IEnumerable<PolicyEntity>> GetPoliciesByStatus(bool isActive)
        {
            return await this.dbContext.Policies.Where(p => p.IsActive == isActive).ToListAsync();
        }
        public async Task<bool> CreatePolicy(PolicyEntity policy)
        {
            await this.dbContext.Policies.AddAsync(policy);
            var isPolicyCreated =await this.dbContext.SaveChangesAsync();
            return isPolicyCreated>0;
        }

        public async Task<bool> UpdatePolicy(PolicyEntity policy)
        {
            this.dbContext.Policies.Update(policy);
            var rowsAffected = await this.dbContext.SaveChangesAsync();
            return rowsAffected > 0;
        }
    }
}
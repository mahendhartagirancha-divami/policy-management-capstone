using CapstoneProject.Data;
using CapstoneProject.Entities;
using Microsoft.EntityFrameworkCore;

namespace CapstoneProject.Repositories
{
    public class PolicyEnrollmentRepository : IPolicyEnrollmentRepository
    {
        private readonly CapstoneDbContext dbContext;

        public PolicyEnrollmentRepository(CapstoneDbContext _dbContext)
        {
            this.dbContext = _dbContext;
        }

        public async Task<IEnumerable<PolicyEnrollmentEntity>> GetAllEnrollmentsAsync()
        {
            return await this.dbContext.PolicyEnrollments
                .Include(e => e.User)
                .Include(e => e.Policy)
                .ToListAsync();
        }

        public async Task<PolicyEnrollmentEntity?> GetEnrollmentByIdAsync(int id)
        {
            return await this.dbContext.PolicyEnrollments
                .Include(e => e.User)
                .Include(e => e.Policy)
                .FirstOrDefaultAsync(e => e.Id == id);
        }

        public async Task<IEnumerable<PolicyEnrollmentEntity>> GetEnrollmentsByUserIdAsync(int userId)
        {
            return await this.dbContext.PolicyEnrollments
                .Include(e => e.User)
                .Include(e => e.Policy)
                .Where(e => e.UserId == userId)
                .ToListAsync();
        }

        public async Task<IEnumerable<PolicyEnrollmentEntity>> GetEnrollmentsByPolicyIdAsync(int policyId)
        {
            return await this.dbContext.PolicyEnrollments
                .Include(e => e.User)
                .Include(e => e.Policy)
                .Where(e => e.PolicyId == policyId)
                .ToListAsync();
        }

        public async Task<IEnumerable<PolicyEnrollmentEntity>> GetEnrollmentsByStatusAsync(string status)
        {
            return await this.dbContext.PolicyEnrollments
                .Include(e => e.User)
                .Include(e => e.Policy)
                .Where(e => e.Status == status)
                .ToListAsync();
        }

        public async Task<PolicyEnrollmentEntity> CreateEnrollmentAsync(PolicyEnrollmentEntity enrollment)
        {
            this.dbContext.PolicyEnrollments.Add(enrollment);
            await this.dbContext.SaveChangesAsync();
            return enrollment;
        }

        public async Task<PolicyEnrollmentEntity> UpdateEnrollmentAsync(PolicyEnrollmentEntity enrollment)
        {
            this.dbContext.PolicyEnrollments.Update(enrollment);
            await this.dbContext.SaveChangesAsync();
            return enrollment;
        }
    }
}

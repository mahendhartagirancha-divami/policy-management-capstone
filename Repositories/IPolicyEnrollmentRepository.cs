using CapstoneProject.Entities;

namespace CapstoneProject.Repositories
{
    public interface IPolicyEnrollmentRepository
    {
        Task<IEnumerable<PolicyEnrollmentEntity>> GetAllEnrollmentsAsync();
        Task<PolicyEnrollmentEntity?> GetEnrollmentByIdAsync(int id);
        Task<IEnumerable<PolicyEnrollmentEntity>> GetEnrollmentsByUserIdAsync(int userId);
        Task<IEnumerable<PolicyEnrollmentEntity>> GetEnrollmentsByStatusAsync(string status);
        Task<PolicyEnrollmentEntity> CreateEnrollmentAsync(PolicyEnrollmentEntity enrollment);
        Task<PolicyEnrollmentEntity> UpdateEnrollmentAsync(PolicyEnrollmentEntity enrollment);
    }
}

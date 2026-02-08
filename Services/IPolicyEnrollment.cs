using CapstoneProject.Entities;
using CapstoneProject.Dtos;

namespace CapstoneProject.Services
{
    public interface IPolicyEnrollmentService
    {
        Task<IEnumerable<PolicyEnrollmentDto>> GetAllEnrollmentsAsync();
        Task<PolicyEnrollmentDto?> GetEnrollmentByIdAsync(int id);
        Task<IEnumerable<PolicyEnrollmentDto>> GetEnrollmentsByUserIdAsync(int userId);
        Task<IEnumerable<PolicyEnrollmentDto>> GetEnrollmentsByStatusAsync(string status);
        Task<PolicyEnrollmentDto> CreateEnrollmentAsync(int userId, CreatePolicyEnrollmentDto createDto);
        Task<PolicyEnrollmentDto?> UpdateEnrollmentStatusAsync(int id, UpdateEnrollmentStatusDto updateDto);
    }
}
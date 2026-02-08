using CapstoneProject.Dtos;
using CapstoneProject.Entities;
using CapstoneProject.Repositories;

namespace CapstoneProject.Services
{
    public class PolicyEnrollmentService : IPolicyEnrollmentService
    {
        private readonly IPolicyEnrollmentRepository enrollmentRepository;
        private readonly IUserRepository userRepository;
        private readonly IPolicyRepository policyRepository;

        public PolicyEnrollmentService(
            IPolicyEnrollmentRepository _enrollmentRepository,
            IUserRepository _userRepository,
            IPolicyRepository _policyRepository)
        {
            this.enrollmentRepository = _enrollmentRepository;
            this.userRepository = _userRepository;
            this.policyRepository = _policyRepository;
        }

        public async Task<IEnumerable<PolicyEnrollmentDto>> GetAllEnrollmentsAsync()
        {
            var enrollments = await this.enrollmentRepository.GetAllEnrollmentsAsync();
            return enrollments.Select(e => MapToDto(e));
        }

        public async Task<PolicyEnrollmentDto?> GetEnrollmentByIdAsync(int id)
        {
            var enrollment = await this.enrollmentRepository.GetEnrollmentByIdAsync(id);
            return enrollment != null ? MapToDto(enrollment) : null;
        }

        public async Task<IEnumerable<PolicyEnrollmentDto>> GetEnrollmentsByUserIdAsync(int userId)
        {
            var enrollments = await this.enrollmentRepository.GetEnrollmentsByUserIdAsync(userId);
            return enrollments.Select(e => MapToDto(e));
        }

        public async Task<IEnumerable<PolicyEnrollmentDto>> GetEnrollmentsByStatusAsync(string status)
        {
            var enrollments = await this.enrollmentRepository.GetEnrollmentsByStatusAsync(status);
            return enrollments.Select(e => MapToDto(e));
        }

        public async Task<PolicyEnrollmentDto> CreateEnrollmentAsync(int userId, CreatePolicyEnrollmentDto createDto)
        {
            // Verify user exists
            var user = await this.userRepository.GetUserById(userId);
            if (user == null)
                throw new InvalidOperationException($"User with ID {userId} not found.");

            // Verify policy exists
            var policy = await this.policyRepository.GetPolicyById(createDto.PolicyId);
            if (policy == null)
                throw new InvalidOperationException($"Policy with ID {createDto.PolicyId} not found.");

            var enrollment = new PolicyEnrollmentEntity
            {
                UserId = userId,
                PolicyId = createDto.PolicyId,
                Status = "Pending",
                RequestedAt = DateTime.UtcNow
            };

            var createdEnrollment = await this.enrollmentRepository.CreateEnrollmentAsync(enrollment);
            
            // Load navigation properties
            createdEnrollment = await this.enrollmentRepository.GetEnrollmentByIdAsync(createdEnrollment.Id);
            
            return MapToDto(createdEnrollment!);
        }

        public async Task<PolicyEnrollmentDto?> UpdateEnrollmentStatusAsync(int id, UpdateEnrollmentStatusDto updateDto)
        {
            var enrollment = await this.enrollmentRepository.GetEnrollmentByIdAsync(id);
            if (enrollment == null)
                throw new KeyNotFoundException($"Enrollment with ID {id} not found.");

            // Validate status
            var validStatuses = new[] { "Pending", "Approved", "Rejected" };
            if (!validStatuses.Contains(updateDto.Status))
                throw new ArgumentException($"Invalid status '{updateDto.Status}'. Valid statuses are: Pending, Approved, Rejected.");

            enrollment.Status = updateDto.Status;
            
            // Set ApprovedAt timestamp when status is Approved
            if (updateDto.Status == "Approved")
            {
                enrollment.ApprovedAt = DateTime.UtcNow;
            }

            var updatedEnrollment = await this.enrollmentRepository.UpdateEnrollmentAsync(enrollment);
            
            // Reload with navigation properties
            updatedEnrollment = await this.enrollmentRepository.GetEnrollmentByIdAsync(updatedEnrollment.Id);
            
            return MapToDto(updatedEnrollment!);
        }

        private PolicyEnrollmentDto MapToDto(PolicyEnrollmentEntity enrollment)
        {
            return new PolicyEnrollmentDto
            {
                Id = enrollment.Id,
                UserId = enrollment.UserId,
                PolicyId = enrollment.PolicyId,
                Status = enrollment.Status,
                RequestedAt = enrollment.RequestedAt,
                ApprovedAt = enrollment.ApprovedAt,
                UserName = enrollment.User?.Name,
                PolicyName = enrollment.Policy?.Name
            };
        }
    }
}

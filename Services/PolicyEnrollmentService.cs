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
        private readonly ILogger<PolicyEnrollmentService> logger;

        public PolicyEnrollmentService(
            IPolicyEnrollmentRepository _enrollmentRepository,
            IUserRepository _userRepository,
            IPolicyRepository _policyRepository,
            ILogger<PolicyEnrollmentService> _logger)
        {
            this.enrollmentRepository = _enrollmentRepository;
            this.userRepository = _userRepository;
            this.policyRepository = _policyRepository;
            this.logger = _logger;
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
            this.logger.LogInformation("Creating enrollment - UserId: {UserId}, PolicyId: {PolicyId}", userId, createDto.PolicyId);
            
            // Verify user exists
            var user = await this.userRepository.GetUserById(userId);
            if (user == null)
            {
                this.logger.LogWarning("Enrollment creation failed: User not found - UserId: {UserId}", userId);
                throw new InvalidOperationException($"User with ID {userId} not found.");
            }

            // Verify policy exists
            var policy = await this.policyRepository.GetPolicyById(createDto.PolicyId);
            if (policy == null)
            {
                this.logger.LogWarning("Enrollment creation failed: Policy not found - PolicyId: {PolicyId}", createDto.PolicyId);
                throw new InvalidOperationException($"Policy with ID {createDto.PolicyId} not found.");
            }

            var enrollment = new PolicyEnrollmentEntity
            {
                UserId = userId,
                PolicyId = createDto.PolicyId,
                Status = "Pending",
                RequestedAt = DateTime.UtcNow
            };

            var createdEnrollment = await this.enrollmentRepository.CreateEnrollmentAsync(enrollment);
            
            this.logger.LogInformation("Enrollment created successfully - EnrollmentId: {EnrollmentId}, UserId: {UserId}, PolicyId: {PolicyId}",
                createdEnrollment.Id, userId, createDto.PolicyId);
            
            // Load navigation properties
            createdEnrollment = await this.enrollmentRepository.GetEnrollmentByIdAsync(createdEnrollment.Id);
            
            return MapToDto(createdEnrollment!);
        }

        public async Task<PolicyEnrollmentDto?> UpdateEnrollmentStatusAsync(int id, UpdateEnrollmentStatusDto updateDto)
        {
            this.logger.LogInformation("Updating enrollment status - EnrollmentId: {EnrollmentId}, NewStatus: {Status}", id, updateDto.Status);
            
            var enrollment = await this.enrollmentRepository.GetEnrollmentByIdAsync(id);
            if (enrollment == null)
            {
                this.logger.LogWarning("Enrollment update failed: Not found - EnrollmentId: {EnrollmentId}", id);
                throw new KeyNotFoundException($"Enrollment with ID {id} not found.");
            }

            // Validate status
            var validStatuses = new[] { "Pending", "Approved", "Rejected" };
            if (!validStatuses.Contains(updateDto.Status))
            {
                this.logger.LogWarning("Enrollment update failed: Invalid status - EnrollmentId: {EnrollmentId}, Status: {Status}", id, updateDto.Status);
                throw new ArgumentException($"Invalid status '{updateDto.Status}'. Valid statuses are: Pending, Approved, Rejected.");
            }

            enrollment.Status = updateDto.Status;
            
            // Set ApprovedAt timestamp when status is Approved
            if (updateDto.Status == "Approved")
            {
                enrollment.ApprovedAt = DateTime.UtcNow;
            }

            var updatedEnrollment = await this.enrollmentRepository.UpdateEnrollmentAsync(enrollment);
            
            this.logger.LogInformation("Enrollment status updated successfully - EnrollmentId: {EnrollmentId}, Status: {Status}",
                id, updateDto.Status);
            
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

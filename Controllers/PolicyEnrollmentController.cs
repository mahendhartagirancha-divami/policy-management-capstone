using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using CapstoneProject.Dtos;
using CapstoneProject.Services;
using System.Security.Claims;

namespace CapstoneProject.Controllers
{
    [ApiController]
    [ServiceFilter(typeof(CapstoneProject.GlobalFilters.GlobalResponseFilter))]
    [ServiceFilter(typeof(CapstoneProject.Filters.GlobalExceptionFilter))]
    [ServiceFilter(typeof(CapstoneProject.Filters.GlobalTimeActionFilter))]
    [Route("api")]
    [Authorize]
    public class PolicyEnrollmentController : ControllerBase
    {
        private readonly IPolicyEnrollmentService enrollmentService;

        public PolicyEnrollmentController(IPolicyEnrollmentService _enrollmentService)
        {
            this.enrollmentService = _enrollmentService;
        }

        // GET: api/my/enrollments
        [HttpGet("my/enrollments")]
        public async Task<IActionResult> GetMyEnrollments()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userIdClaim) || !int.TryParse(userIdClaim, out int userId))
                return Unauthorized(new { message = "Invalid user token" });

            var enrollments = await this.enrollmentService.GetEnrollmentsByUserIdAsync(userId);
            return Ok(enrollments);
        }

        // GET: api/enrollments/{id}
        [HttpGet("enrollments/{id}")]
        public async Task<IActionResult> GetEnrollmentById(int id)
        {
            var enrollment = await this.enrollmentService.GetEnrollmentByIdAsync(id);
            if (enrollment == null)
                return NotFound(new { message = $"Enrollment with ID {id} not found" });

            return Ok(enrollment);
        }

        // GET: api/admin/enrollments?status=Pending
        [HttpGet("admin/enrollments")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetAdminEnrollments([FromQuery] string? status = null)
        {
            if (string.IsNullOrEmpty(status))
            {
                var allEnrollments = await this.enrollmentService.GetAllEnrollmentsAsync();
                return Ok(allEnrollments);
            }

            var enrollments = await this.enrollmentService.GetEnrollmentsByStatusAsync(status);
            return Ok(enrollments);
        }

        // POST: api/admin/enrollments/{id}/approve
        [HttpPost("admin/enrollments/{id}/approve")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> ApproveEnrollment(int id)
        {
            var updateDto = new UpdateEnrollmentStatusDto { Status = "Approved" };
            var enrollment = await this.enrollmentService.UpdateEnrollmentStatusAsync(id, updateDto);
            
            if (enrollment == null)
                return NotFound(new { message = $"Enrollment with ID {id} not found" });

            return Ok(new { message = "Enrollment approved successfully", enrollment });
        }

        // POST: api/admin/enrollments/{id}/reject
        [HttpPost("admin/enrollments/{id}/reject")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> RejectEnrollment(int id)
        {
            var updateDto = new UpdateEnrollmentStatusDto { Status = "Rejected" };
            var enrollment = await this.enrollmentService.UpdateEnrollmentStatusAsync(id, updateDto);
            
            if (enrollment == null)
                return NotFound(new { message = $"Enrollment with ID {id} not found" });

            return Ok(new { message = "Enrollment rejected successfully", enrollment });
        }

        // POST: api/policies/{policyId}/enroll
        [HttpPost("policies/{policyId}/enroll")]
        public async Task<IActionResult> EnrollInPolicy(int policyId)
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userIdClaim) || !int.TryParse(userIdClaim, out int userId))
                return Unauthorized(new { message = "Invalid user token" });

            var createDto = new CreatePolicyEnrollmentDto { PolicyId = policyId };

            var enrollment = await this.enrollmentService.CreateEnrollmentAsync(userId, createDto);
            return CreatedAtAction(nameof(GetEnrollmentById), new { id = enrollment.Id }, enrollment);
        }
    }
}

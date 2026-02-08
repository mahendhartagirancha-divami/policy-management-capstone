using System.ComponentModel.DataAnnotations;

namespace CapstoneProject.Dtos
{
    public class PolicyEnrollmentDto
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public int PolicyId { get; set; }
        public string Status { get; set; } = string.Empty;
        public DateTime RequestedAt { get; set; }
        public DateTime? ApprovedAt { get; set; }
        
        // Additional info
        public string? UserName { get; set; }
        public string? PolicyName { get; set; }
    }

    public class CreatePolicyEnrollmentDto
    {
        [Required(ErrorMessage = "Policy ID is required")]
        public int PolicyId { get; set; }
    }

    public class UpdateEnrollmentStatusDto
    {
        [Required(ErrorMessage = "Status is required")]
        [RegularExpression("^(Pending|Approved|Rejected)$", ErrorMessage = "Status must be Pending, Approved, or Rejected")]
        public string Status { get; set; } = string.Empty;
    }
}

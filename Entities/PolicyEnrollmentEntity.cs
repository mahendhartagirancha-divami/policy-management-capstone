using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace CapstoneProject.Entities
{
    [Table("policy_enrollments")]
    [Index(nameof(UserId), nameof(PolicyId), IsUnique = true)]
    public class PolicyEnrollmentEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("id")]
        public int Id { get; set; }

        
        [Column("user_id")]
        public int UserId { get; set; }

        
        [Column("policy_id")]
        public int PolicyId { get; set; }

        [Column("status")]
        public string Status { get; set; } = "Pending"; // Pending / Approved / Rejected

        [Column("requested_at")]
        public DateTime RequestedAt { get; set; }

        [Column("approved_at")]
        public DateTime? ApprovedAt { get; set; }

        // Navigation properties
        [ForeignKey("UserId")]
        public UserEntity User { get; set; } = null!;

        [ForeignKey("PolicyId")]
        public PolicyEntity Policy { get; set; } = null!;
    }
}

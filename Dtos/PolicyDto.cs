using System.ComponentModel.DataAnnotations;

namespace CapstoneProject.Dtos
{
    // DTO for returning policy data
    public class PolicyDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public decimal PremiumAmount { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
    }

    // DTO for creating a new policy
    public class CreatePolicyDto
    {
        [Required(ErrorMessage = "Name is required")]
        [MinLength(3)]
        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;
        
        [Required(ErrorMessage = "Description is required")]
        [MaxLength(500)]
        public string Description { get; set; } = string.Empty;
        
        [Required(ErrorMessage = "Premium amount is required")]
        [Range(1, 100000, ErrorMessage = "Premium amount must be positive")]
        public decimal PremiumAmount { get; set; }
        
        public bool IsActive { get; set; } = true;
    }

    // DTO for updating a policy
    public class UpdatePolicyDto
    {
        [Required(ErrorMessage = "Name is required")]
        [MinLength(3)]
        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;
        
        [Required(ErrorMessage = "Description is required")]
        [MaxLength(1000)]
        public string Description { get; set; } = string.Empty;
        
        [Required(ErrorMessage = "Premium amount is required")]
        [Range(1, double.MaxValue, ErrorMessage = "Premium amount must be positive")]
        public decimal PremiumAmount { get; set; }
        public bool IsActive { get; set; }
    }

    // DTO for toggling policy status
    public class PolicyStatusDto
    {
        [Required(ErrorMessage = "IsActive status is required")]
        public bool IsActive { get; set; }
    }
}

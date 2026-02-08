using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using CapstoneProject.Dtos;

namespace CapstoneProject.Controllers
{
    [ApiController]
    [ServiceFilter(typeof(CapstoneProject.GlobalFilters.GlobalResponseFilter))]
    [ServiceFilter(typeof(CapstoneProject.Filters.GlobalExceptionFilter))]
    [ServiceFilter(typeof(CapstoneProject.Filters.GlobalTimeActionFilter))]
    [Route("/api/policies")]
    public class PolicyController : ControllerBase
    {
        private readonly Services.IPolicyService policyService;
        public PolicyController(Services.IPolicyService _policyService)
        {
            this.policyService = _policyService;
        }

        // GET: /api/policies - Returns only active policies
        [HttpGet(Name = "")]
        public async Task<IActionResult> GetPolicies()
        {
            var policies = await this.policyService.GetPoliciesByStatus(true);
            return Ok(policies);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetPolicyById(int id)
        {
            var policy = await this.policyService.GetPolicyById(id);
            if(policy == null){
                throw new KeyNotFoundException($"Policy with id {id} not found");
            }
            return Ok(policy);
        }

        [HttpGet("/search")]
        public async Task<IActionResult> SearchPolicies([FromQuery] int minAmount, [FromQuery] int maxAmount)
        {
            var policies = await this.policyService.SearchPolicies(minAmount, maxAmount);
            return Ok(policies);
        }

        [HttpGet("/status")]
        public async Task<IActionResult> GetPoliciesByStatus([FromQuery] bool isActive)
        {
            var policies = await this.policyService.GetPoliciesByStatus(isActive);
            return Ok(policies);
        }

        // POST: /api/admin/policies - Add new policy (Admin only)
        [HttpPost("/api/admin/policies")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> CreateAdminPolicy([FromBody] CreatePolicyDto createPolicyDto)
        {
            if (!ModelState.IsValid)
            {
                var errors = string.Join("; ", ModelState.Values
                    .SelectMany(v => v.Errors)
                    .Select(e => e.ErrorMessage));
                throw new ArgumentException($"Validation failed: {errors}");
            }

            var createdPolicy = await this.policyService.CreatePolicy(createPolicyDto);
            return CreatedAtAction(nameof(GetPolicyById), new { id = createdPolicy?.Id }, createdPolicy);
        }

        // PUT: /api/admin/policies/{id} - Update policy (Admin only)
        [HttpPut("/api/admin/policies/{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> UpdateAdminPolicy(int id, [FromBody] UpdatePolicyDto updatePolicyDto)
        {
            if (!ModelState.IsValid)
            {
                var errors = string.Join("; ", ModelState.Values
                    .SelectMany(v => v.Errors)
                    .Select(e => e.ErrorMessage));
                throw new ArgumentException($"Validation failed: {errors}");
            }

            var updatedPolicy = await this.policyService.UpdatePolicy(id, updatePolicyDto);
            if (updatedPolicy == null)
                throw new KeyNotFoundException($"Policy with id {id} not found");

            return Ok(updatedPolicy);
        }

        // PATCH: /api/admin/policies/{id}/status - Activate/Deactivate policy (Admin only)
        [HttpPatch("/api/admin/policies/{id}/status")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> TogglePolicyStatus(int id, [FromBody] PolicyStatusDto statusDto)
        {
            if (!ModelState.IsValid)
            {
                var errors = string.Join("; ", ModelState.Values
                    .SelectMany(v => v.Errors)
                    .Select(e => e.ErrorMessage));
                throw new ArgumentException($"Validation failed: {errors}");
            }

            var existingPolicy = await this.policyService.GetPolicyById(id);
            if (existingPolicy == null)
                throw new KeyNotFoundException($"Policy with id {id} not found");

            var updateDto = new UpdatePolicyDto
            {
                Name = existingPolicy.Name,
                Description = existingPolicy.Description,
                PremiumAmount = existingPolicy.PremiumAmount,
                IsActive = statusDto.IsActive
            };

            var updatedPolicy = await this.policyService.UpdatePolicy(id, updateDto);
            return Ok(updatedPolicy);
        }
        
    }
}
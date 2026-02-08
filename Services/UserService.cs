using CapstoneProject.Entities;
using CapstoneProject.Repositories;
using CapstoneProject.Dtos;

namespace CapstoneProject.Services
{
    public class UserService : IUserService
    {
        private readonly IUserRepository userRepository;
        private readonly ILogger<UserService> logger;

        public UserService(IUserRepository _userRepository, ILogger<UserService> _logger)
        {
            this.userRepository = _userRepository;
            this.logger = _logger;
        }

        // Helper method to map Entity to DTO
        private UserDto MapToDto(UserEntity user)
        {
            return new UserDto
            {
                Id = user.Id,
                Name = user.Name,
                Email = user.Email,
                Role = user.Role
            };
        }
        public async Task<IEnumerable<UserDto>> GetAllUsers()
        {
            var users = await this.userRepository.GetAllUsers();
            return users.Select(u => MapToDto(u));
        }

        public async Task<UserDto?> GetUserById(int id)
        {
            var user = await this.userRepository.GetUserById(id);
            return user != null ? MapToDto(user) : null;
        }

        public async Task<UserDto> CreateUser(CreateUserDto createUserDto)
        {
            this.logger.LogInformation("Creating user - Email: {Email}, Role: {Role}", createUserDto.Email, createUserDto.Role);
            
            var user = new UserEntity
            {
                Name = createUserDto.Name,
                Email = createUserDto.Email,
                Role = createUserDto.Role,
                Password = BCrypt.Net.BCrypt.HashPassword(createUserDto.Password),
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            var createdUser = await this.userRepository.CreateUser(user);
            
            this.logger.LogInformation("User created successfully - UserId: {UserId}, Email: {Email}", 
                createdUser.Id, createdUser.Email);
            
            return MapToDto(createdUser);
        }

        public async Task<UserDto> UpdateUser(int id, UpdateUserDto updateUserDto)
        {
            this.logger.LogInformation("Updating user - UserId: {UserId}", id);
            
            var existingUser = await this.userRepository.GetUserById(id);
            if (existingUser == null)
            {
                this.logger.LogWarning("User update failed: Not found - UserId: {UserId}", id);
                throw new KeyNotFoundException($"User with id {id} not found");
            }

            existingUser.Name = updateUserDto.Name ?? existingUser.Name;
            existingUser.Email = updateUserDto.Email ?? existingUser.Email;
            existingUser.Role = updateUserDto.Role ?? existingUser.Role;
            if (updateUserDto.Password != null)
            {
                existingUser.Password = BCrypt.Net.BCrypt.HashPassword(updateUserDto.Password);
                this.logger.LogInformation("User password updated - UserId: {UserId}", id);
            }
            existingUser.UpdatedAt = DateTime.UtcNow;

            var updatedUser = await this.userRepository.UpdateUser(existingUser);
            
            this.logger.LogInformation("User updated successfully - UserId: {UserId}, Email: {Email}", 
                id, updatedUser.Email);
            
            return MapToDto(updatedUser);
        }
    }
}

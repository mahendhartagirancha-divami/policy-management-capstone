using CapstoneProject.Entities;
using CapstoneProject.Repositories;
using CapstoneProject.Dtos;

namespace CapstoneProject.Services
{
    public class UserService : IUserService
    {
        private readonly IUserRepository userRepository;

        public UserService(IUserRepository _userRepository)
        {
            this.userRepository = _userRepository;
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
            return MapToDto(createdUser);
        }

        public async Task<UserDto> UpdateUser(int id, UpdateUserDto updateUserDto)
        {
            var existingUser = await this.userRepository.GetUserById(id);
            if (existingUser == null)
                throw new KeyNotFoundException($"User with id {id} not found");

            existingUser.Name = updateUserDto.Name ?? existingUser.Name;
            existingUser.Email = updateUserDto.Email ?? existingUser.Email;
            existingUser.Role = updateUserDto.Role ?? existingUser.Role;
            if (updateUserDto.Password != null)
            {
                existingUser.Password = BCrypt.Net.BCrypt.HashPassword(updateUserDto.Password);
            }
            existingUser.UpdatedAt = DateTime.UtcNow;

            var updatedUser = await this.userRepository.UpdateUser(existingUser);
            return MapToDto(updatedUser);
        }
    }
}

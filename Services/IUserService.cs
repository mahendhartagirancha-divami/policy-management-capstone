using CapstoneProject.Dtos;

namespace CapstoneProject.Services
{
    public interface IUserService
    {
        Task<IEnumerable<UserDto>> GetAllUsers();
        Task<UserDto?> GetUserById(int id);
        Task<UserDto> CreateUser(CreateUserDto createUserDto);
        Task<UserDto?> UpdateUser(int id, UpdateUserDto updateUserDto);
    }
}

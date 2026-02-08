using CapstoneProject.Entities;

namespace CapstoneProject.Repositories
{
    public interface IUserRepository
    {
        Task<IEnumerable<UserEntity>> GetAllUsers();
        Task<UserEntity?> GetUserById(int id);
        Task<UserEntity?> GetUserByEmail(string email);
        Task<UserEntity> CreateUser(UserEntity user);
        Task<UserEntity> UpdateUser(UserEntity user);
    }
}

using CapstoneProject.Data;
using CapstoneProject.Entities;
using Microsoft.EntityFrameworkCore;

namespace CapstoneProject.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly CapstoneDbContext dbContext;

        public UserRepository(CapstoneDbContext _dbContext)
        {
            this.dbContext = _dbContext;
        }

        public async Task<IEnumerable<UserEntity>> GetAllUsers()
        {
            return await this.dbContext.Users.ToListAsync();
        }

        public async Task<UserEntity?> GetUserById(int id)
        {
            return await this.dbContext.Users.FindAsync(id);
        }

        public async Task<UserEntity?> GetUserByEmail(string email)
        {
            return await this.dbContext.Users.FirstOrDefaultAsync(u => u.Email == email);
        }

        public async Task<UserEntity> CreateUser(UserEntity user)
        {
            this.dbContext.Users.Add(user);
            await this.dbContext.SaveChangesAsync();
            return user;
        }

        public async Task<UserEntity> UpdateUser(UserEntity user)
        {
            this.dbContext.Users.Update(user);
            await this.dbContext.SaveChangesAsync();
            return user;
        }
    }
}

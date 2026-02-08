using Microsoft.EntityFrameworkCore;
namespace CapstoneProject.Data
{
    public class CapstoneDbContext: DbContext
    {
        public CapstoneDbContext(DbContextOptions<CapstoneDbContext> options): base(options)
        {

        }

        public DbSet<Entities.PolicyEntity> Policies { get; set; }
        public DbSet<Entities.UserEntity> Users { get; set; }
        public DbSet<Entities.PolicyEnrollmentEntity> PolicyEnrollments { get; set; }
    }
}
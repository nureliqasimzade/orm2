using Microsoft.EntityFrameworkCore;
using orm2.Entities;

namespace orm2.DataAccess
{
    public class OneToOneDbContext : DbContext
    {
        public DbSet<User> Users { get; set; }
        public DbSet<Profile> Profiles { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=.;Database=OneToOneUserProfileDb;Trusted_Connection=True;TrustServerCertificate=True;");
        }
    }
}
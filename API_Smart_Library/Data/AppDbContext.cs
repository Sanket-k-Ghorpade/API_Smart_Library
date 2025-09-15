using API_Smart_Library.Models;
using Microsoft.EntityFrameworkCore;
namespace API_Smart_Library.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext() { }

        public AppDbContext(DbContextOptions options) : base(options)
        {
        }

        public virtual DbSet<Book> Books { get; set; }

        public virtual DbSet<Author> Authors { get; set; }

        public virtual DbSet<User> Users { get; set; }

        public virtual DbSet<UserRole> UserRoles { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<UserRole>()
                .HasData(new UserRole { RoleId = 1, Role = Role.ADMIN },
                new UserRole { RoleId = 2, Role = Role.MEMBER });
        }
    }
}

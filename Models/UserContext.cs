
using Microsoft.EntityFrameworkCore;
using APIAuthentication.Models;


namespace APIAuthentication.Models
{
    public class UserContext:DbContext
    {
        public DbSet<Teacher> Teachers { get; set; }
        public DbSet<User> Users { get; set; }

        public UserContext(DbContextOptions<UserContext> options)
           : base(options)
        {

        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Teacher>().ToTable("Teachers");
            modelBuilder.Entity<User>().ToTable("Users");
        }
    }
}

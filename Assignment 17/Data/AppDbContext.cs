using Microsoft.EntityFrameworkCore;
using Assignment_17.Models;

namespace Assignment_17.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<Student> Students { get; set; }
        public DbSet<Employee> Employees { get; set; }
        public DbSet<User> Users { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                // 🔐 My credentials
                optionsBuilder.UseNpgsql("Host=localhost;Port=5432;Database=NewStudentPortal;Username=postgres;Password=root123;");
            }
        }
    }
}
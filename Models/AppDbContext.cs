using Microsoft.EntityFrameworkCore;

namespace StudentMaagementSystem.Models
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Student> Students { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Seed sample data
            modelBuilder.Entity<Student>().HasData(
                new Student
                {
                    Id = 1,
                    FirstName = "Aanya",
                    LastName = "Sharma",
                    Email = "aanya.sharma@example.com",
                    PhoneNumber = "9876543210",
                    DateOfBirth = new DateTime(2001, 4, 15),
                    Course = "Computer Science"
                },
                new Student
                {
                    Id = 2,
                    FirstName = "Rohan",
                    LastName = "Mehta",
                    Email = "rohan.mehta@example.com",
                    PhoneNumber = "9123456789",
                    DateOfBirth = new DateTime(2000, 8, 22),
                    Course = "Electronics"
                }
            );
        }
    }
}
using Microsoft.EntityFrameworkCore;
using WebAPI.Models.Courses;
using WebAPI.Models.Students;
using WebAPI.Models.Users;

namespace WebAPI.DbContexts
{
    public class ApplicationContext : DbContext
    {
        public DbSet<User> Users { get; set; } = null;
        public DbSet<Course> Courses { get; set; } = null;
        public DbSet<Student> Students { get; set; } = null;
        public DbSet<Enrollment> Enrollments { get; set; } = null;
        public DbSet<StudentProgress> StudentProgresses { get; set; } = null;
        public DbSet<UserFile> UserFiles { get; set; } = null;

        public ApplicationContext()
        {
            //Database.EnsureCreated();
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            //base.OnConfiguring(optionsBuilder);
            var connectionString = Environment.GetEnvironmentVariable("EDUCATION_DB_CONNECTION")
                ?? "Host=localhost;Port=5432;Database=WebAPIDb;Username=postgres;Password=S5SLV6STRZ9";
            optionsBuilder.UseNpgsql(connectionString);
        }
    }
}

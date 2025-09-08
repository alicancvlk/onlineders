using Microsoft.EntityFrameworkCore;
using OnlineDers.Entities;
using System.Reflection;
using OnlineDers.Entities.Configurations;

namespace OnlineDers.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<User> Users => Set<User>();
        public DbSet<Role> Roles => Set<Role>();
        public DbSet<UserRole> UserRoles => Set<UserRole>();
        public DbSet<Course> Courses => Set<Course>();
        public DbSet<Lesson> Lessons => Set<Lesson>();
        public DbSet<Enrollment> Enrollments => Set<Enrollment>();
        public DbSet<Assignment> Assignments => Set<Assignment>();
        public DbSet<Submission> Submissions => Set<Submission>();
        public DbSet<QuizQuestion> QuizQuestions => Set<QuizQuestion>();
        public DbSet<QuizAnswer> QuizAnswers => Set<QuizAnswer>();
        public DbSet<CourseComment> CourseComments => Set<CourseComment>();
        public DbSet<ErrorLog> ErrorLogs => Set<ErrorLog>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Apply configurations from the Entities assembly
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(UserConfiguration).Assembly);
            
            // Seed roles
            var roleAdminId = new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa");
            var roleInstructorId = new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb");
            var roleStudentId = new Guid("cccccccc-cccc-cccc-cccc-cccccccccccc");
            modelBuilder.Entity<Role>().HasData(
                new Role { Id = roleAdminId, Name = "Admin" },
                new Role { Id = roleInstructorId, Name = "Eğitmen" },
                new Role { Id = roleStudentId, Name = "Öğrenci" }
            );
            base.OnModelCreating(modelBuilder);
        }
    }
}



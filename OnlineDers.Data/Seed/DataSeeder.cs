using System;
using System.Linq;
using System.Threading.Tasks;
using BCrypt.Net;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using OnlineDers.Entities;

namespace OnlineDers.Data.Seed
{
    public static class DataSeeder
    {
        public static async Task RunAsync(AppDbContext db, ILogger logger)
        {
            // 1) ROLES (use Turkish names consistent with the app)
            var roles = new[] { "Admin", "Eğitmen", "Öğrenci" };
            foreach (var roleName in roles)
            {
                if (!await db.Roles.AnyAsync(x => x.Name == roleName))
                {
                    db.Roles.Add(new Role { Name = roleName });
                }
            }
            await db.SaveChangesAsync();

            // Helper: role ids
            var adminRoleId = await db.Roles.Where(x => x.Name == "Admin").Select(x => x.Id).FirstAsync();
            var instrRoleId = await db.Roles.Where(x => x.Name == "Eğitmen").Select(x => x.Id).FirstAsync();
            var studRoleId = await db.Roles.Where(x => x.Name == "Öğrenci").Select(x => x.Id).FirstAsync();

            // 2) USERS (Email unique)
            // Admin
            var adminEmail = "admin@onlineders.local";
            var admin = await db.Users.FirstOrDefaultAsync(u => u.Email == adminEmail);
            if (admin is null)
            {
                admin = new User
                {
                    FullName = "Sistem Yöneticisi",
                    Email = adminEmail,
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword("Admin*123"),
                    CreatedAt = DateTime.UtcNow,
                    IsActive = true
                };
                db.Users.Add(admin);
                await db.SaveChangesAsync();
                db.UserRoles.Add(new UserRole { UserId = admin.Id, RoleId = adminRoleId });
                await db.SaveChangesAsync();
            }

            // Instructor
            var instEmail = "hoca@onlineders.local";
            var inst = await db.Users.FirstOrDefaultAsync(u => u.Email == instEmail);
            if (inst is null)
            {
                inst = new User
                {
                    FullName = "Örnek Eğitmen",
                    Email = instEmail,
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword("Hoca*123"),
                    CreatedAt = DateTime.UtcNow,
                    IsActive = true
                };
                db.Users.Add(inst);
                await db.SaveChangesAsync();
                db.UserRoles.Add(new UserRole { UserId = inst.Id, RoleId = instrRoleId });
                await db.SaveChangesAsync();
            }

            // Student
            var studEmail = "ogrenci@onlineders.local";
            var stu = await db.Users.FirstOrDefaultAsync(u => u.Email == studEmail);
            if (stu is null)
            {
                stu = new User
                {
                    FullName = "Örnek Öğrenci",
                    Email = studEmail,
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword("Ogrenci*123"),
                    CreatedAt = DateTime.UtcNow,
                    IsActive = true
                };
                db.Users.Add(stu);
                await db.SaveChangesAsync();
                db.UserRoles.Add(new UserRole { UserId = stu.Id, RoleId = studRoleId });
                await db.SaveChangesAsync();
            }

            // 3) COURSE
            var courseTitle = "ASP.NET Core Web API’ye Giriş";
            var course = await db.Courses.FirstOrDefaultAsync(c => c.Title == courseTitle && c.InstructorId == inst.Id);
            if (course is null)
            {
                course = new Course
                {
                    Title = courseTitle,
                    Description = "Temel kavramlar, controller/service/repository akışı.",
                    Category = "Backend",
                    InstructorId = inst.Id,
                    CreatedAt = DateTime.UtcNow,
                    IsPublished = true
                };
                db.Courses.Add(course);
                await db.SaveChangesAsync();
            }

            // 4) LESSONS (2 items)
            if (!await db.Lessons.AnyAsync(l => l.CourseId == course.Id))
            {
                db.Lessons.AddRange(
                    new Lesson { CourseId = course.Id, Title = "1) Proje Yapısı ve Katmanlar", OrderNo = 1, DurationSeconds = 600 },
                    new Lesson { CourseId = course.Id, Title = "2) Controller-Service-Repo Akışı", OrderNo = 2, DurationSeconds = 900 }
                );
                await db.SaveChangesAsync();
            }

            // 5) ASSIGNMENT (1 item)
            var asgTitle = "Ödev 1 - Basit CRUD";
            var asg = await db.Assignments.FirstOrDefaultAsync(a => a.CourseId == course.Id && a.Title == asgTitle);
            if (asg is null)
            {
                asg = new Assignment
                {
                    CourseId = course.Id,
                    Title = asgTitle,
                    Description = "Basit bir CRUD akışını uçtan uca uygula.",
                    DueDate = DateTime.UtcNow.AddDays(7),
                    MaxPoint = 100
                };
                db.Assignments.Add(asg);
                await db.SaveChangesAsync();
            }

            // 6) QUIZ (2 questions)
            if (!await db.QuizQuestions.AnyAsync(q => q.CourseId == course.Id))
            {
                db.QuizQuestions.AddRange(
                    new QuizQuestion
                    {
                        CourseId = course.Id,
                        QuestionText = ".NET’te Web API için varsayılan minimal hosting sınıfı nedir?",
                        OptionA = "WebApplication",
                        OptionB = "HostBuilder",
                        OptionC = "IApplicationBuilder",
                        OptionD = "Startup",
                        CorrectOption = "A"
                    },
                    new QuizQuestion
                    {
                        CourseId = course.Id,
                        QuestionText = "HTTP GET için doğru attribute hangisi?",
                        OptionA = "[HttpPost]",
                        OptionB = "[HttpPut]",
                        OptionC = "[HttpGet]",
                        OptionD = "[HttpDelete]",
                        CorrectOption = "C"
                    }
                );
                await db.SaveChangesAsync();
            }

            // 7) ENROLLMENT (enroll student to course)
            var enrolled = await db.Enrollments.AnyAsync(e => e.UserId == stu.Id && e.CourseId == course.Id);
            if (!enrolled)
            {
                db.Enrollments.Add(new Enrollment
                {
                    UserId = stu.Id,
                    CourseId = course.Id,
                    EnrolledAt = DateTime.UtcNow,
                    ProgressPercent = 0
                });
                await db.SaveChangesAsync();
            }

            logger.LogInformation(
                "Seed tamamlandı: Admin={AdminEmail}, Instructor={InstEmail}, Student={StudEmail}, CourseId={CourseId}",
                adminEmail, instEmail, studEmail, course.Id);
        }
    }
}



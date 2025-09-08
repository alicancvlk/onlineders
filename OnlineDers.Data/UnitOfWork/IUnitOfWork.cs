using OnlineDers.Data.Repositories;
using OnlineDers.Entities;

namespace OnlineDers.Data.UnitOfWork
{
    public interface IUnitOfWork : IAsyncDisposable
    {
        // Strongly-typed repositories
        IGenericRepository<User> Users { get; }
        IGenericRepository<Role> Roles { get; }
        IGenericRepository<Course> Courses { get; }
        IGenericRepository<Lesson> Lessons { get; }
        IGenericRepository<Enrollment> Enrollments { get; }
        IGenericRepository<Assignment> Assignments { get; }
        IGenericRepository<Submission> Submissions { get; }
        IGenericRepository<QuizQuestion> QuizQuestions { get; }
        IGenericRepository<QuizAnswer> QuizAnswers { get; }
        IGenericRepository<CourseComment> CourseComments { get; }
        IGenericRepository<ErrorLog> ErrorLogs { get; }
        IGenericRepository<UserRole> UserRoles { get; }

        // Generic access
        IGenericRepository<TEntity> GetRepository<TEntity>() where TEntity : class;

        // Save
        Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);

        // Optional transactions
        Task BeginTransactionAsync(CancellationToken cancellationToken = default);
        Task CommitAsync(CancellationToken cancellationToken = default);
        Task RollbackAsync(CancellationToken cancellationToken = default);
    }
}



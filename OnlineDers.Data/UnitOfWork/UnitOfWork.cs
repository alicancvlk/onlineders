using Microsoft.EntityFrameworkCore.Storage;
using OnlineDers.Data.Repositories;
using OnlineDers.Entities;

namespace OnlineDers.Data.UnitOfWork
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly AppDbContext _dbContext;
        private IDbContextTransaction? _currentTransaction;

        public IGenericRepository<User> Users { get; }
        public IGenericRepository<Role> Roles { get; }
        public IGenericRepository<Course> Courses { get; }
        public IGenericRepository<Lesson> Lessons { get; }
        public IGenericRepository<Enrollment> Enrollments { get; }
        public IGenericRepository<Assignment> Assignments { get; }
        public IGenericRepository<Submission> Submissions { get; }
        public IGenericRepository<QuizQuestion> QuizQuestions { get; }
        public IGenericRepository<QuizAnswer> QuizAnswers { get; }
        public IGenericRepository<CourseComment> CourseComments { get; }
        public IGenericRepository<ErrorLog> ErrorLogs { get; }
        public IGenericRepository<UserRole> UserRoles { get; }

        public UnitOfWork(AppDbContext dbContext)
        {
            _dbContext = dbContext;
            Users = new GenericRepository<User>(_dbContext);
            Roles = new GenericRepository<Role>(_dbContext);
            Courses = new GenericRepository<Course>(_dbContext);
            Lessons = new GenericRepository<Lesson>(_dbContext);
            Enrollments = new GenericRepository<Enrollment>(_dbContext);
            Assignments = new GenericRepository<Assignment>(_dbContext);
            Submissions = new GenericRepository<Submission>(_dbContext);
            QuizQuestions = new GenericRepository<QuizQuestion>(_dbContext);
            QuizAnswers = new GenericRepository<QuizAnswer>(_dbContext);
            CourseComments = new GenericRepository<CourseComment>(_dbContext);
            ErrorLogs = new GenericRepository<ErrorLog>(_dbContext);
            UserRoles = new GenericRepository<UserRole>(_dbContext);
        }

        public IGenericRepository<TEntity> GetRepository<TEntity>() where TEntity : class
        {
            return new GenericRepository<TEntity>(_dbContext);
        }

        public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            return await _dbContext.SaveChangesAsync(cancellationToken);
        }

        public async Task BeginTransactionAsync(CancellationToken cancellationToken = default)
        {
            if (_currentTransaction != null)
            {
                return;
            }
            _currentTransaction = await _dbContext.Database.BeginTransactionAsync(cancellationToken);
        }

        public async Task CommitAsync(CancellationToken cancellationToken = default)
        {
            if (_currentTransaction == null)
            {
                return;
            }
            await _currentTransaction.CommitAsync(cancellationToken);
            await _currentTransaction.DisposeAsync();
            _currentTransaction = null;
        }

        public async Task RollbackAsync(CancellationToken cancellationToken = default)
        {
            if (_currentTransaction == null)
            {
                return;
            }
            await _currentTransaction.RollbackAsync(cancellationToken);
            await _currentTransaction.DisposeAsync();
            _currentTransaction = null;
        }

        public async ValueTask DisposeAsync()
        {
            if (_currentTransaction != null)
            {
                await _currentTransaction.DisposeAsync();
                _currentTransaction = null;
            }
            await _dbContext.DisposeAsync();
        }
    }
}



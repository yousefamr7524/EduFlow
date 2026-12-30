using EduFlow.Domain.Common;
using EduFlow.Domain.Entities;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace EduFlow.Infrastructure.Persistence.Context
{
    public class EduDbContext : IdentityDbContext<ApplicationUser>
    {
        public EduDbContext(DbContextOptions<EduDbContext> options)
            : base(options)
        {
        }

        // 🧱 DbSets
        public DbSet<AccessCodes> AccessCodes { get; set; }
        public DbSet<Booking> Bookings { get; set; }
        public DbSet<Material> Materials { get; set; }
        public DbSet<Session> Sessions { get; set; }
        public DbSet<Notification> Notifications { get; set; }
        public DbSet<WaitingListEntry> WaitingListEntries { get; set; }
        public DbSet<Subject> Subjects { get; set; }
        public DbSet<Room> Rooms { get; set; }
        public DbSet<TeacherSubject> TeacherSubjects { get; set; }
        public DbSet<Package> Packages { get; set; }
        public DbSet<StudentSubscription> StudentSubscriptions { get; set; }
        public DbSet<TeacherRating> TeacherRatings { get; set; }

        // 🔥 Quiz System
        public DbSet<Quiz> Quizzes { get; set; }
        public DbSet<Question> Questions { get; set; }
        public DbSet<Choice> Choices { get; set; }
        public DbSet<QuizAttempt> QuizAttempts { get; set; }
        public DbSet<StudentAnswer> StudentAnswers { get; set; }

        // ⚡ Auditing (CreatedAt / UpdatedAt)
        public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            foreach (var entry in ChangeTracker.Entries<AuditableEntity>())
            {
                if (entry.State == EntityState.Added)
                {
                    entry.Entity.CreatedAt = DateTime.UtcNow;
                    entry.Entity.UpdatedAt = DateTime.UtcNow;
                }

                if (entry.State == EntityState.Modified)
                {
                    entry.Entity.UpdatedAt = DateTime.UtcNow;
                }
            }

            return await base.SaveChangesAsync(cancellationToken);
        }

        // 🔥 Model Configurations
        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // 📦 Apply Fluent Configurations
            builder.ApplyConfigurationsFromAssembly(typeof(EduDbContext).Assembly);

            // 🟢 GLOBAL SOFT DELETE FILTER (IMPORTANT)
            builder.Entity<ApplicationUser>()
                .HasQueryFilter(u => !u.IsDeleted);

            foreach (var entityType in builder.Model.GetEntityTypes())
            {
                // ⚡ Apply Soft Delete to ALL entities implementing BaseEntity
                if (typeof(BaseEntity).IsAssignableFrom(entityType.ClrType))
                {
                    var isDeletedProp = entityType.FindProperty("IsDeleted");

                    if (isDeletedProp != null)
                    {
                        // dynamic filter: e => !e.IsDeleted
                        builder.Entity(entityType.ClrType)
                            .HasQueryFilter(CreateIsDeletedFilter(entityType.ClrType));
                    }

                    // ⚡ RowVersion Concurrency
                    var rowVersion = entityType.FindProperty("RowVersion");

                    if (rowVersion != null)
                    {
                        rowVersion.IsConcurrencyToken = true;
                        rowVersion.ValueGenerated =
                            Microsoft.EntityFrameworkCore.Metadata.ValueGenerated.OnAddOrUpdate;
                    }
                }
            }
        }

        private static LambdaExpression CreateIsDeletedFilter(Type type)
        {
            var param = Expression.Parameter(type, "e");
            var prop = Expression.Property(param, "IsDeleted");
            var body = Expression.Not(prop);

            return Expression.Lambda(body, param);
        }
    }
}
using EduFlow.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

public class QuizAttemptConfiguration : IEntityTypeConfiguration<QuizAttempt>
{
    public void Configure(EntityTypeBuilder<QuizAttempt> builder)
    {
        builder.ToTable("QuizAttempts");

        builder.HasKey(a => a.Id);

        builder.Property(a => a.StartTime)
            .IsRequired();

        builder.Property(a => a.EndTime)
            .IsRequired();

        builder.Property(a => a.Score)
            .HasDefaultValue(0);

        builder.Property(a => a.IsSubmitted)
            .HasDefaultValue(false);

        builder.Property(a => a.RowVersion)
            .IsRowVersion();

        builder.HasOne(a => a.Quiz)
            .WithMany(q => q.Attempts)
            .HasForeignKey(a => a.QuizId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(a => a.Student)
            .WithMany()
            .HasForeignKey(a => a.StudentId)
            .OnDelete(DeleteBehavior.Restrict);

        // 🔥 Unique Attempt
        builder.HasIndex(a => new { a.QuizId, a.StudentId })
            .IsUnique();

        builder.HasIndex(a => a.StudentId);
        builder.HasIndex(a => a.QuizId);
    }
}
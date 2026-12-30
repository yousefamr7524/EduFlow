using EduFlow.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

public class QuizConfiguration : IEntityTypeConfiguration<Quiz>
{
    public void Configure(EntityTypeBuilder<Quiz> builder)
    {
        builder.ToTable("Quizzes");

        builder.HasKey(q => q.Id);

        builder.Property(q => q.Title)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(q => q.DurationMinutes)
            .IsRequired();

        builder.Property(q => q.StartTime)
            .IsRequired();

        builder.Property(q => q.EndTime)
            .IsRequired();

        builder.Property(q => q.IsPublished)
            .HasDefaultValue(false);

        builder.Property(q => q.MaxAttempts)
            .HasDefaultValue(1);

        builder.HasOne(q => q.Session)
            .WithMany()
            .HasForeignKey(q => q.SessionId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(q => q.SessionId);
        builder.HasIndex(q => q.IsPublished);
    }
}
using EduFlow.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

public class StudentAnswerConfiguration : IEntityTypeConfiguration<StudentAnswer>
{
    public void Configure(EntityTypeBuilder<StudentAnswer> builder)
    {
        builder.ToTable("StudentAnswers");

        builder.HasKey(a => a.Id);

        builder.Property(a => a.IsCorrect)
            .HasDefaultValue(false);

        builder.HasOne(a => a.Attempt)
            .WithMany(at => at.Answers)
            .HasForeignKey(a => a.AttemptId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(a => a.Question)
            .WithMany()
            .HasForeignKey(a => a.QuestionId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(a => a.SelectedChoice)
            .WithMany()
            .HasForeignKey(a => a.SelectedChoiceId)
            .OnDelete(DeleteBehavior.Restrict);

        // 🔥 منع تكرار إجابة نفس السؤال
        builder.HasIndex(a => new { a.AttemptId, a.QuestionId })
            .IsUnique();

        builder.HasIndex(a => a.AttemptId);
        builder.HasIndex(a => a.QuestionId);
    }
}
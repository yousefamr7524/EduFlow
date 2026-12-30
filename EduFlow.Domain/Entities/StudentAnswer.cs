using EduFlow.Domain.Common;

public class StudentAnswer : BaseEntity
{
    public int AttemptId { get; set; }
    public QuizAttempt Attempt { get; set; }

    public int QuestionId { get; set; }
    public Question Question { get; set; }

    public int? SelectedChoiceId { get; set; }
    public Choice? SelectedChoice { get; set; }

    public string? TextAnswer { get; set; } // للـ Short Answer

    public bool IsCorrect { get; set; }
}
using EduFlow.Domain.Common;
using EduFlow.Domain.Entities;

public class Quiz : AuditableEntity
{
    public string Title { get; set; }
    public string? Description { get; set; }

    public int SessionId { get; set; }
    public Session Session { get; set; }

    public int DurationMinutes { get; set; }

    public DateTime StartTime { get; set; }
    public DateTime EndTime { get; set; }

    public bool IsPublished { get; set; }

    public int MaxAttempts { get; set; } = 1;

    public bool ShuffleQuestions { get; set; }
    public bool ShuffleChoices { get; set; }

    public ICollection<Question> Questions { get; set; }
    public ICollection<QuizAttempt> Attempts { get; set; }
}
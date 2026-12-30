using EduFlow.Domain.Common;

public class Question : BaseEntity
{
    public string Text { get; set; }

    public QuestionType Type { get; set; } // MCQ / TrueFalse / ShortAnswer

    public int Points { get; set; }

    public int QuizId { get; set; }
    public Quiz Quiz { get; set; }

    public ICollection<Choice> Choices { get; set; }
}
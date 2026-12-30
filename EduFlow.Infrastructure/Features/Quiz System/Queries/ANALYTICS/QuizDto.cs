using System.Collections.Generic;

namespace EduFlow.Infrastructure.Features.QuizSystem.Query.Dtos
{
    public class QuizDto
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public int Duration { get; set; }
        public bool IsPublished { get; set; }

        public List<QuestionDto> Questions { get; set; }
    }

    public class QuestionDto
    {
        public int Id { get; set; }
        public string Text { get; set; }
        public double Points { get; set; }

        public List<ChoiceDto> Choices { get; set; }
    }

    public class ChoiceDto
    {
        public int Id { get; set; }
        public string Text { get; set; }
    }
}
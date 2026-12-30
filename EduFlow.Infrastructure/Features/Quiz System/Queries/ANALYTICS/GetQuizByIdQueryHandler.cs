using EduFlow.Application.Interfaces.UnitOfWork;
using EduFlow.Infrastructure.Features.QuizSystem.Query.Dtos;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace EduFlow.Infrastructure.Features.QuizSystem.Query
{
    public class GetQuizByIdQueryHandler : IRequestHandler<GetQuizByIdQuery, QuizDto>
    {
        private readonly IUnitOfWork _unitOfWork;

        public GetQuizByIdQueryHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<QuizDto> Handle(GetQuizByIdQuery request, CancellationToken cancellationToken)
        {
            var quiz = await _unitOfWork.Quizzes
                .GetQueryable()
                .Include(q => q.Questions)
                    .ThenInclude(q => q.Choices)
                .FirstOrDefaultAsync(q => q.Id == request.QuizId);

            if (quiz == null)
                throw new Exception("Quiz not found");

            return new QuizDto
            {
                Id = quiz.Id,
                Title = quiz.Title,
                Duration = quiz.DurationMinutes, // Fixed: use DurationMinutes property from Quiz
                IsPublished = quiz.IsPublished,
                Questions = quiz.Questions.Select(q => new QuestionDto
                {
                    Id = q.Id,
                    Text = q.Text,
                    Points = q.Points,
                    Choices = q.Choices.Select(c => new ChoiceDto
                    {
                        Id = c.Id,
                        Text = c.Text
                    }).ToList()
                }).ToList()
            };
        }
    }
}
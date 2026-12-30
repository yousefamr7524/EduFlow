using EduFlow.Application.Interfaces.UnitOfWork;
using EduFlow.Domain.Entities;
using MediatR;

public class CreateQuizHandler : IRequestHandler<CreateQuizCommand, int>
{
    private readonly IUnitOfWork _unitOfWork;

    public CreateQuizHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<int> Handle(CreateQuizCommand request, CancellationToken cancellationToken)
    {
        await _unitOfWork.BeginTransactionAsync();

        try
        {
            var quiz = new Quiz
            {
                SessionId = request.SessionId,
                Title = request.Title,
                Description = request.Description,
                DurationMinutes = request.DurationMinutes,
                StartTime = request.StartTime,
                EndTime = request.EndTime,
                IsPublished = false
            };

            await _unitOfWork.Quizzes.AddAsync(quiz);
            await _unitOfWork.SaveChangesAsync();

            await _unitOfWork.CommitAsync();

            return quiz.Id;
        }
        catch
        {
            await _unitOfWork.RollbackAsync();
            throw;
        }
    }
}
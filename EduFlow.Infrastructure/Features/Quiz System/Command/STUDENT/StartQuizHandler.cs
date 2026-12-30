using EduFlow.Application.Interfaces.UnitOfWork;
using MediatR;

public class StartQuizHandler : IRequestHandler<StartQuizCommand, int>
{
    private readonly IUnitOfWork _unitOfWork;

    public StartQuizHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<int> Handle(StartQuizCommand request, CancellationToken cancellationToken)
    {
        await _unitOfWork.BeginTransactionAsync();

        try
        {
            var quiz = await _unitOfWork.Quizzes.GetByIdAsync(request.QuizId);

            if (quiz == null || !quiz.IsPublished)
                throw new Exception("Quiz not available");

            var attempt = new QuizAttempt
            {
                QuizId = quiz.Id,
                StudentId = request.StudentId,
                StartTime = DateTime.UtcNow,
                EndTime = DateTime.UtcNow.AddMinutes(quiz.DurationMinutes),
                IsSubmitted = false
            };

            await _unitOfWork.QuizAttempts.AddAsync(attempt);
            await _unitOfWork.SaveChangesAsync();

            await _unitOfWork.CommitAsync();

            return attempt.Id;
        }
        catch
        {
            await _unitOfWork.RollbackAsync();
            throw;
        }
    }
}
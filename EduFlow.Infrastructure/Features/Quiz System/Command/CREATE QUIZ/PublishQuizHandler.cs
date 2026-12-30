using EduFlow.Application.Interfaces.UnitOfWork;
using MediatR;

public class PublishQuizHandler : IRequestHandler<PublishQuizCommand, bool>
{
    private readonly IUnitOfWork _unitOfWork;

    public PublishQuizHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<bool> Handle(PublishQuizCommand request, CancellationToken cancellationToken)
    {
        await _unitOfWork.BeginTransactionAsync();

        try
        {
            var quiz = await _unitOfWork.Quizzes.GetByIdAsync(request.QuizId);

            if (quiz == null)
                throw new Exception("Quiz not found");

            quiz.IsPublished = true;

            _unitOfWork.Quizzes.Update(quiz);

            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitAsync();

            return true;
        }
        catch
        {
            await _unitOfWork.RollbackAsync();
            throw;
        }
    }
}
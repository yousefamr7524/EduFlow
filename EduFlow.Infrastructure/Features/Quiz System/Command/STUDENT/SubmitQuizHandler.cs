using EduFlow.Application.Interfaces.UnitOfWork;
using MediatR;

public class SubmitQuizHandler : IRequestHandler<SubmitQuizCommand, double>
{
    private readonly IUnitOfWork _unitOfWork;

    public SubmitQuizHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<double> Handle(SubmitQuizCommand request, CancellationToken cancellationToken)
    {
        await _unitOfWork.BeginTransactionAsync();

        try
        {
            var attempt = await _unitOfWork.QuizAttempts
                .GetAttemptWithAnswersAsync(request.AttemptId);

            if (attempt == null || attempt.IsSubmitted)
                throw new Exception("Invalid attempt");

            double score = 0;

            foreach (var ans in attempt.Answers)
            {
                if (ans.SelectedChoice.IsCorrect)
                    score += ans.Question.Points;
            }

            attempt.Score = score;
            attempt.IsSubmitted = true;

            _unitOfWork.QuizAttempts.Update(attempt);

            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitAsync();

            return score;
        }
        catch
        {
            await _unitOfWork.RollbackAsync();
            throw;
        }
    }
}
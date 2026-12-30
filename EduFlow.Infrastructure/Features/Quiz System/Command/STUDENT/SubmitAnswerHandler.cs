using EduFlow.Application.Interfaces.UnitOfWork;
using MediatR;

public class SubmitAnswerHandler : IRequestHandler<SubmitAnswerCommand, bool>
{
    private readonly IUnitOfWork _unitOfWork;

    public SubmitAnswerHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<bool> Handle(SubmitAnswerCommand request, CancellationToken cancellationToken)
    {
        await _unitOfWork.BeginTransactionAsync();

        try
        {
            var answer = new StudentAnswer
            {
                AttemptId = request.AttemptId,
                QuestionId = request.QuestionId,
                SelectedChoiceId = request.ChoiceId
            };

            await _unitOfWork.StudentAnswers.AddAsync(answer);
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
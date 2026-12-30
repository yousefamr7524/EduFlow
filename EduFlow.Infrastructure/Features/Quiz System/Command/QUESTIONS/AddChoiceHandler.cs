using EduFlow.Application.Interfaces.UnitOfWork;
using MediatR;

public class AddChoiceHandler : IRequestHandler<AddChoiceCommand, int>
{
    private readonly IUnitOfWork _unitOfWork;

    public AddChoiceHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<int> Handle(AddChoiceCommand request, CancellationToken cancellationToken)
    {
        await _unitOfWork.BeginTransactionAsync();

        try
        {
            var choice = new Choice
            {
                QuestionId = request.QuestionId,
                Text = request.Text,
                IsCorrect = request.IsCorrect
            };

            await _unitOfWork.Choices.AddAsync(choice);
            await _unitOfWork.SaveChangesAsync();

            await _unitOfWork.CommitAsync();

            return choice.Id;
        }
        catch
        {
            await _unitOfWork.RollbackAsync();
            throw;
        }
    }
}
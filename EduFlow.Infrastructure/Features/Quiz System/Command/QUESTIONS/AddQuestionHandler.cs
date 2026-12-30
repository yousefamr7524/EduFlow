using EduFlow.Application.Interfaces.UnitOfWork;
using MediatR;

public class AddQuestionHandler : IRequestHandler<AddQuestionCommand, int>
{
    private readonly IUnitOfWork _unitOfWork;

    public AddQuestionHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<int> Handle(AddQuestionCommand request, CancellationToken cancellationToken)
    {
        await _unitOfWork.BeginTransactionAsync();

        try
        {
            var quiz = await _unitOfWork.Quizzes.GetByIdAsync(request.QuizId);

            if (quiz == null)
                throw new Exception("Quiz not found");

            if (quiz.IsPublished)
                throw new Exception("Quiz is published");

            var question = new Question
            {
                QuizId = request.QuizId,
                Text = request.Text,
                Points = request.Points
            };

            await _unitOfWork.Questions.AddAsync(question);
            await _unitOfWork.SaveChangesAsync();

            await _unitOfWork.CommitAsync();

            return question.Id;
        }
        catch
        {
            await _unitOfWork.RollbackAsync();
            throw;
        }
    }
}
using EduFlow.Application.Interfaces.UnitOfWork;
using MediatR;

public class GetQuizResultsHandler : IRequestHandler<GetQuizResultsQuery, List<QuizResultDto>>
{
    private readonly IUnitOfWork _unitOfWork;

    public GetQuizResultsHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<List<QuizResultDto>> Handle(GetQuizResultsQuery request, CancellationToken cancellationToken)
    {
        var attempts = await _unitOfWork.QuizAttempts
            .GetResultsByQuizIdAsync(request.QuizId);

        return attempts.Select(x => new QuizResultDto
        {
            StudentId = x.StudentId,
            StudentName = x.Student.Name,
            Score = x.Score,
            IsSubmitted = x.IsSubmitted,
            SubmittedAt = x.UpdatedAt ?? default
        }).ToList();
    }
}
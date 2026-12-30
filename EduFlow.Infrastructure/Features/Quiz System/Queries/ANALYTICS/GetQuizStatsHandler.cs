using EduFlow.Application.Interfaces.UnitOfWork;
using MediatR;

public class GetQuizStatsHandler : IRequestHandler<GetQuizStatsQuery, QuizStatsDto>
{
    private readonly IUnitOfWork _unitOfWork;

    public GetQuizStatsHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<QuizStatsDto> Handle(GetQuizStatsQuery request, CancellationToken cancellationToken)
    {
        var attempts = await _unitOfWork.QuizAttempts
            .GetResultsByQuizIdAsync(request.QuizId);

        if (!attempts.Any())
            return new QuizStatsDto();

        var total = attempts.Count();
        var avg = attempts.Average(x => x.Score);
        var passed = attempts.Count(x => x.Score >= 50); // مثال

        return new QuizStatsDto
        {
            TotalStudents = total,
            AverageScore = avg,
            SuccessRate = (passed * 100.0) / total
        };
    }
}
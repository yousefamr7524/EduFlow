using EduFlow.Application.Interfaces.UnitOfWork;
using MediatR;

public class GetStudentPerformanceHandler : IRequestHandler<GetStudentPerformanceQuery, StudentPerformanceDto>
{
    private readonly IUnitOfWork _unitOfWork;

    public GetStudentPerformanceHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<StudentPerformanceDto> Handle(GetStudentPerformanceQuery request, CancellationToken cancellationToken)
    {
        var attempts = await _unitOfWork.QuizAttempts
            .GetByStudentIdAsync(request.StudentId);

        if (!attempts.Any())
            return new StudentPerformanceDto();

        return new StudentPerformanceDto
        {
            TotalQuizzes = attempts.Count(),
            AverageScore = attempts.Average(x => x.Score),
            HighestScore = attempts.Max(x => x.Score),
            LowestScore = attempts.Min(x => x.Score)
        };
    }
}
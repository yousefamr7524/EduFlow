using MediatR;

public record GetStudentPerformanceQuery(string StudentId)
    : IRequest<StudentPerformanceDto>;
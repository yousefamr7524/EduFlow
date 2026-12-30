using MediatR;

public record CreateQuizCommand(
    int SessionId,
    string Title,
    string? Description,
    int DurationMinutes,
    DateTime StartTime,
    DateTime EndTime
) : IRequest<int>;
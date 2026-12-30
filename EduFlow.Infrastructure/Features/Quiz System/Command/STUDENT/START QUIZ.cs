using MediatR;

public record StartQuizCommand(
    string StudentId,
    int QuizId
) : IRequest<int>;
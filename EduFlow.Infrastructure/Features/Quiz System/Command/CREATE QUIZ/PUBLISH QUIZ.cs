using MediatR;

public record PublishQuizCommand(int QuizId) : IRequest<bool>;
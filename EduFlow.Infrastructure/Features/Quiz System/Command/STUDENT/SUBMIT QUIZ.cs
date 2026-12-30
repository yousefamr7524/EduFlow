using MediatR;

public record SubmitQuizCommand(int AttemptId) : IRequest<double>;
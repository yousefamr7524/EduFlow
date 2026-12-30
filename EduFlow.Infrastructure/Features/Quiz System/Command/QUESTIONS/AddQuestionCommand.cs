using MediatR;

public record AddQuestionCommand(
    int QuizId,
    string Text,
    int Points
) : IRequest<int>;
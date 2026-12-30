using MediatR;

public record AddChoiceCommand(
    int QuestionId,
    string Text,
    bool IsCorrect
) : IRequest<int>;
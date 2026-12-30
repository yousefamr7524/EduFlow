using MediatR;

public record SubmitAnswerCommand(
    int AttemptId,
    int QuestionId,
    int ChoiceId
) : IRequest<bool>;
using MediatR;

public record GetQuizResultsQuery(int QuizId)
    : IRequest<List<QuizResultDto>>;
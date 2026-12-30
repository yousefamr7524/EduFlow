using MediatR;

public record GetQuizStatsQuery(int QuizId)
    : IRequest<QuizStatsDto>;
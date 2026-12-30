using EduFlow.Infrastructure.Features.QuizSystem.Query;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/analytics/quizzes")]
public class QuizAnalyticsController : ControllerBase
{
    private readonly IMediator _mediator;

    public QuizAnalyticsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet("{quizId}/results")]
    [Authorize(Roles = "Teacher")]
    public async Task<IActionResult> GetResults(int quizId)
    {
        var result = await _mediator.Send(new GetQuizResultsQuery(quizId));
        return Ok(result);
    }

    [HttpGet("{quizId}/stats")]
    [Authorize(Roles = "Teacher")]
    public async Task<IActionResult> GetStats(int quizId)
    {
        var result = await _mediator.Send(new GetQuizStatsQuery(quizId));
        return Ok(result);
    }

    [HttpGet("student/{studentId}")]
    [Authorize(Roles = "Teacher")]
    public async Task<IActionResult> StudentPerformance(string studentId)
    {
        var result = await _mediator.Send(new GetStudentPerformanceQuery(studentId));
        return Ok(result);
    }
}
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
namespace EduFlow.Infrastructure.Features.QuizSystem.Query;

[ApiController]
[Route("api/quizzes")]
[Authorize(Roles = "Teacher")]
public class QuizController : ControllerBase
{
    private readonly IMediator _mediator;

    public QuizController(IMediator mediator)
    {
        _mediator = mediator;
    }

   
    [HttpPost]
    public async Task<IActionResult> Create(CreateQuizCommand command)
    {
        var result = await _mediator.Send(command);
        return Ok(new { QuizId = result });
    }

   
    [HttpPost("{quizId}/publish")]
    public async Task<IActionResult> Publish(int quizId)
    {
        var result = await _mediator.Send(new PublishQuizCommand(quizId));
        return Ok(result);
    }

    [HttpGet("{quizId}")]
    public async Task<IActionResult> GetById(int quizId)
    {
        var result = await _mediator.Send(new GetQuizByIdQuery(quizId));
        return Ok(result);
    }
}
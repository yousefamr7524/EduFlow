using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/questions")]
[Authorize(Roles = "Teacher")]
public class QuestionController : ControllerBase
{
    private readonly IMediator _mediator;

    public QuestionController(IMediator mediator)
    {
        _mediator = mediator;
    }

    // 🟢 Add Question
    [HttpPost]
    public async Task<IActionResult> Add(AddQuestionCommand command)
    {
        var result = await _mediator.Send(command);
        return Ok(new { QuestionId = result });
    }
}
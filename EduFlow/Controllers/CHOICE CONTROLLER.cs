using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/choices")]
[Authorize(Roles = "Teacher")]
public class ChoiceController : ControllerBase
{
    private readonly IMediator _mediator;

    public ChoiceController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpPost]
    public async Task<IActionResult> Add(AddChoiceCommand command)
    {
        var result = await _mediator.Send(command);
        return Ok(new { ChoiceId = result });
    }
}
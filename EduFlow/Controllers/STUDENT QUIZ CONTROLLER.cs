using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

[ApiController]
[Route("api/student/quizzes")]
[Authorize(Roles = "Student")]
public class StudentQuizController : ControllerBase
{
    private readonly IMediator _mediator;

    public StudentQuizController(IMediator mediator)
    {
        _mediator = mediator;
    }

    private string GetStudentId()
    {
        return User.Claims.FirstOrDefault(c => c.Type == "id")?.Value;
    }

    [HttpPost("{quizId}/start")]
    public async Task<IActionResult> Start(int quizId)
    {
        var studentId = GetStudentId();
        var result = await _mediator.Send(new StartQuizCommand(studentId, quizId));

        return Ok(new { AttemptId = result });
    }

    [HttpPost("answer")]
    public async Task<IActionResult> SubmitAnswer(SubmitAnswerCommand command)
    {
        var result = await _mediator.Send(command);
        return Ok(result);
    }

    [HttpPost("submit")]
    public async Task<IActionResult> SubmitQuiz(SubmitQuizCommand command)
    {
        var result = await _mediator.Send(command);
        return Ok(new { Score = result });
    }
}
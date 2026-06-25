using System.Security.Claims;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StackOverflowLite.Application.Questions;

namespace StackOverflowLite.API.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class QuestionsController : ControllerBase
{
    private readonly IMediator _mediator;

    public QuestionsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpPost]
    public async Task<IActionResult> CreateQuestion([FromBody] CreateQuestionRequest request)
    {
        var authorId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (string.IsNullOrEmpty(authorId))
        {
            return Unauthorized(new { message = "Invalid Token. User ID not found." });
        }

        var command = new CreateQuestionCommand(request.Title, request.Description, authorId, request.Tags);
        var questionId = await _mediator.Send(command);

        return Ok(new { message = "Question created successfully!", questionId = questionId });
    }

    [HttpGet]
    [AllowAnonymous]
    public async Task<IActionResult> GetQuestions()
    {
        var questions = await _mediator.Send(new GetAllQuestionsQuery());
        return Ok(questions);
    }

    [HttpPatch("{id}/vote")]
    [Authorize]
    public async Task<IActionResult> VoteQuestion(Guid id, [FromQuery] bool isUpvote)
    {
        var success = await _mediator.Send(new VoteQuestionCommand(id, isUpvote));

        if (!success)
        {
            return NotFound(new { message = "Question not found." });
        }

        return Ok(new { message = isUpvote ? "Upvoted successfully!" : "Downvoted successfully!" });
    }
}


public record CreateQuestionRequest(string Title, string Description, List<string> Tags);
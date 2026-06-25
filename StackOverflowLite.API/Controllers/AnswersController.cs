using System.Security.Claims;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StackOverflowLite.Application.Answers;

namespace StackOverflowLite.API.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class AnswersController : ControllerBase
{
    private readonly IMediator _mediator;

    public AnswersController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpPost]
    public async Task<IActionResult> CreateAnswer([FromBody] CreateAnswerRequest request)
    {
        var authorId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (string.IsNullOrEmpty(authorId))
        {
            return Unauthorized(new { message = "Invalid Token." });
        }

        var command = new CreateAnswerCommand(request.QuestionId, request.Content, authorId);
        var answerId = await _mediator.Send(command);

        return Ok(new { message = "Answer posted successfully!", answerId = answerId });
    }

    [HttpGet("question/{questionId}")]
    [AllowAnonymous]
    public async Task<IActionResult> GetAnswers(Guid questionId)
    {
        var answers = await _mediator.Send(new GetAnswersByQuestionIdQuery(questionId));
        return Ok(answers);
    }

    [HttpPatch("{answerId}/accept")]
    public async Task<IActionResult> AcceptAnswer(Guid answerId)
    {

        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (string.IsNullOrEmpty(userId))
        {
            return Unauthorized(new { message = "Invalid Token." });
        }

        var command = new AcceptAnswerCommand(answerId, userId);
        var success = await _mediator.Send(command);

        if (!success)
        {
            return BadRequest(new { message = "Failed to accept answer. You might not be the author of the question, or the answer does not exist." });
        }

        return Ok(new { message = "Answer accepted successfully!" });
    }

    [HttpPatch("{id}/vote")]
    [Authorize]
    public async Task<IActionResult> VoteAnswer(Guid id, [FromQuery] bool isUpvote)
    {
        var success = await _mediator.Send(new VoteAnswerCommand(id, isUpvote));

        if (!success)
        {
            return NotFound(new { message = "Answer not found." });
        }

        return Ok(new { message = isUpvote ? "Upvoted successfully!" : "Downvoted successfully!" });
    }
}

public record CreateAnswerRequest(Guid QuestionId, string Content);
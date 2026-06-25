using MediatR;
using Microsoft.AspNetCore.Mvc;
using StackOverflowLite.Application.Users;

namespace StackOverflowLite.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{

    private readonly IMediator _mediator;

    public AuthController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterUserCommand command)
    {

        var result = await _mediator.Send(command);

        if (result)
        {
            return Ok(new { message = "User registered successfully!" });
        }

        return BadRequest(new { message = "User registration failed. Email or Username might be taken, or password is too weak." });
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginUserCommand command)
    {
        var token = await _mediator.Send(command);

        if (token == null)
        {
            return Unauthorized(new { message = "Invalid username or password." });
        }

        return Ok(new { token = token, message = "Login successful!" });
    }
}
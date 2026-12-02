using Authentication.Application.Users.Commands;
using Authentication.Application.Users.Commands.Queries;
using Authentication.Application.Users.Dtos;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Authentication.Api.Controllers;

public class UsersController(ISender Mediator) : BaseController(Mediator)
{
    [HttpPost]
    public async Task<IActionResult> Register([FromBody] CreateUserDto dto, CancellationToken ct = default)
    {
        return StatusCode(StatusCodes.Status201Created, await Mediator.Send(new RegisterUserCommand(dto), ct));
    }

    [HttpGet]
    public async Task<IActionResult> GetUsers(CancellationToken ct = default)
    {
        return Ok(await Mediator.Send(new GetUsersQuery(), ct));
    }
}

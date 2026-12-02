using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Authentication.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class BaseController(ISender mediator) : ControllerBase
{
    protected ISender Mediator { get; } = mediator;
}

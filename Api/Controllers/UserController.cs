using Autenticul.Gaming.Application.Features.Users.Commands.Login;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Autenticul.Gaming.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UserController : ControllerBase
    {
        private readonly IMediator _mediator;

        public UserController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost("login", Name = "LoginUser")]
        public async Task<ActionResult<LoginUserCommandResponse>> Login([FromForm] LoginUserCommand loginUserCommand)
        {
            var response = await _mediator.Send(loginUserCommand);
            return response.Success ? Ok(response) : Unauthorized(response);
        }
    }
}

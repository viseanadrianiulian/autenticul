using MediatR;

namespace Autenticul.Gaming.Application.Features.Users.Commands.Login
{
    public class LoginUserCommand : IRequest<LoginUserCommandResponse>
    {
        public string UserName { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }
}

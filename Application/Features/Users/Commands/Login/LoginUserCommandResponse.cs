using Autenticul.Gaming.Application.Responses;

namespace Autenticul.Gaming.Application.Features.Users.Commands.Login
{
    public class LoginUserCommandResponse : BaseResponse
    {
        public string? JwtToken { get; set; } = string.Empty;
        public DateTime? ExpiresIn { get; set; }
    }
}

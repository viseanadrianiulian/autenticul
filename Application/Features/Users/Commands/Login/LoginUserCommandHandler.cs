using Autenticul.Gaming.Application.Contracts.Persistence;
using MediatR;

namespace Autenticul.Gaming.Application.Features.Users.Commands.Login
{
    public class LoginUserCommandHandler : IRequestHandler<LoginUserCommand, LoginUserCommandResponse>
    {
        private readonly IUserRepository _userRepository;

        public LoginUserCommandHandler(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public async Task<LoginUserCommandResponse> Handle(LoginUserCommand command, CancellationToken cancellationToken)
        {
            var response = new LoginUserCommandResponse();

            if (string.IsNullOrWhiteSpace(command.UserName) || string.IsNullOrWhiteSpace(command.Password))
            {
                response.Success = false;
                response.Message = "Completează numele de utilizator și parola.";
                return response;
            }

            var result = await _userRepository.LoginUserAsync(new UserDto { Username = command.UserName.Trim(), Password = command.Password });
            if (result is null)
            {
                response.Success = false;
                response.Message = "Numele de utilizator sau parola nu sunt corecte.";
                return response;
            }

            response.JwtToken = result.Value.Token;
            response.ExpiresIn = DateTime.UtcNow.AddHours(2);
            response.UserName = result.Value.User.UserName;
            response.IsAdmin = result.Value.User.IsAdmin;
            return response;
        }
    }
}

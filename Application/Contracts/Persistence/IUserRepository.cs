using Autenticul.Gaming.Application.Features.Users;
using Autenticul.Gaming.Domain.Entities;

namespace Autenticul.Gaming.Application.Contracts.Persistence
{
    public interface IUserRepository : IAsyncRepository<User>
    {
        Task<User?> GetByUserNameAsync(string userName);

        /// <summary>Verifică parola și întoarce utilizatorul și token-ul JWT, sau null.</summary>
        Task<(User User, string Token)?> LoginUserAsync(UserDto user);
    }
}

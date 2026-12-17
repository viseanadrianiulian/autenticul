using Autenticul.Gaming.Application.Contracts.Persistence;
using Autenticul.Gaming.Application.Features.Users;
using Autenticul.Gaming.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace Autenticul.Gaming.Persistence.Repositories
{
    public class UserRepository : BaseRepository<User>, IUserRepository
    {
        public const string AdminRole = "Admin";

        private readonly IConfiguration _configuration;

        public UserRepository(GamingDbContext dbContext, IConfiguration configuration) : base(dbContext)
        {
            _configuration = configuration;
        }

        public Task<User?> GetByUserNameAsync(string userName) =>
            _dbContext.Users.FirstOrDefaultAsync(x => x.UserName == userName);

        public async Task<(User User, string Token)?> LoginUserAsync(UserDto user)
        {
            var dbUser = await GetByUserNameAsync(user.Username);
            if (dbUser is null || string.IsNullOrEmpty(dbUser.Password))
            {
                return null;
            }

            bool ok;
            try
            {
                ok = BCrypt.Net.BCrypt.Verify(user.Password, dbUser.Password);
            }
            catch (BCrypt.Net.SaltParseException)
            {
                ok = false; // parolă salvată într-un format greșit
            }

            return ok ? (dbUser, GenerateJwtToken(dbUser)) : null;
        }

        private string GenerateJwtToken(User user)
        {
            var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]!));
            var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

            var claims = new List<Claim>
            {
                new(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new(ClaimTypes.Name, user.UserName),
            };
            if (user.IsAdmin)
            {
                claims.Add(new Claim(ClaimTypes.Role, AdminRole));
            }

            var token = new JwtSecurityToken(
                issuer: _configuration["Jwt:Issuer"],
                audience: _configuration["Jwt:Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddHours(2),
                signingCredentials: credentials);

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}

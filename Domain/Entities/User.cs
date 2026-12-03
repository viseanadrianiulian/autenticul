using Autenticul.Gaming.Domain.Common;

namespace Autenticul.Gaming.Domain.Entities
{
    public class User : AuditableEntity
    {
        public string UserName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;

        /// <summary>Doar administratorii pot scrie și edita articole.</summary>
        public bool IsAdmin { get; set; }
    }
}

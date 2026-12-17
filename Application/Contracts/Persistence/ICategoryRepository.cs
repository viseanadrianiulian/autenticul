using Autenticul.Gaming.Domain.Entities;

namespace Autenticul.Gaming.Application.Contracts.Persistence
{
    public interface ICategoryRepository : IAsyncRepository<Category>
    {
        /// <summary>Toate categoriile active, ordonate după SortOrder.</summary>
        Task<List<Category>> GetActiveAsync();
    }
}

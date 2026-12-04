using Autenticul.Gaming.Domain.Entities;

namespace Autenticul.Gaming.Application.Contracts.Persistence
{
    public enum ArticleSort
    {
        Recent,
        Popular
    }

    public interface IArticleRepository : IAsyncRepository<Article>
    {
        /// <summary>Articole publicate din subcategoriile date (toate, dacă lista e goală), cu subcategoria inclusă.</summary>
        Task<(List<Article> Items, int Total)> GetPublishedAsync(IReadOnlyCollection<Guid> categoryIds, ArticleSort sort, int skip, int take, string? tag = null);

        /// <summary>Articol publicat după slug, cu subcategoria și categoria părinte incluse.</summary>
        Task<Article?> GetPublishedBySlugAsync(string slug);

        Task<Article?> GetWithCategoryAsync(Guid id);
        Task<List<Article>> GetAllWithCategoryAsync();
        Task<bool> SlugExistsAsync(string slug, Guid? exceptId);
        Task<bool> IncrementViewCountAsync(Guid id);
    }
}

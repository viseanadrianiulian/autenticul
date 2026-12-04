using Autenticul.Gaming.Application.Contracts.Persistence;
using Autenticul.Gaming.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Autenticul.Gaming.Persistence.Repositories
{
    public class ArticleRepository : BaseRepository<Article>, IArticleRepository
    {
        public ArticleRepository(GamingDbContext dbContext) : base(dbContext) { }

        public async Task<(List<Article> Items, int Total)> GetPublishedAsync(
            IReadOnlyCollection<Guid> categoryIds, ArticleSort sort, int skip, int take, string? tag = null)
        {
            var query = _dbContext.Articles.AsNoTracking().Where(a => a.IsPublished);
            if (categoryIds.Count > 0)
            {
                query = query.Where(a => categoryIds.Contains(a.CategoryId));
            }
            if (tag != null)
            {
                query = query.Where(a => a.Tags.Contains(tag));
            }

            var total = await query.CountAsync();
            if (take <= 0 || total == 0)
            {
                return (new List<Article>(), total);
            }

            query = sort == ArticleSort.Popular
                ? query.OrderByDescending(a => a.ViewCount).ThenByDescending(a => a.PublishedDate)
                : query.OrderByDescending(a => a.PublishedDate).ThenByDescending(a => a.CreatedDate);

            var items = await query
                .Include(a => a.Category).ThenInclude(c => c.Parent)
                .Skip(skip)
                .Take(take)
                .ToListAsync();

            return (items, total);
        }

        public Task<Article?> GetPublishedBySlugAsync(string slug) =>
            _dbContext.Articles.AsNoTracking()
                .Include(a => a.Category).ThenInclude(c => c.Parent)
                .FirstOrDefaultAsync(a => a.Slug == slug && a.IsPublished);

        public Task<Article?> GetWithCategoryAsync(Guid id) =>
            _dbContext.Articles.AsNoTracking()
                .Include(a => a.Category).ThenInclude(c => c.Parent)
                .FirstOrDefaultAsync(a => a.Id == id);

        public Task<List<Article>> GetAllWithCategoryAsync() =>
            _dbContext.Articles.AsNoTracking()
                .Include(a => a.Category).ThenInclude(c => c.Parent)
                .OrderByDescending(a => a.LastModifiedDate ?? a.CreatedDate)
                .ToListAsync();

        public Task<bool> SlugExistsAsync(string slug, Guid? exceptId) =>
            _dbContext.Articles.AnyAsync(a => a.Slug == slug && (exceptId == null || a.Id != exceptId));

        public async Task<bool> IncrementViewCountAsync(Guid id)
        {
            // Actualizare atomică, fără să încărcăm articolul; doar pentru articole publicate.
            var rows = await _dbContext.Articles
                .Where(a => a.Id == id && a.IsPublished)
                .ExecuteUpdateAsync(s => s.SetProperty(a => a.ViewCount, a => a.ViewCount + 1));
            return rows > 0;
        }
    }
}

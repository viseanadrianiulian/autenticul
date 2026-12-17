using Autenticul.Gaming.Application.Contracts.Persistence;
using Autenticul.Gaming.Application.Exceptions;
using MediatR;

namespace Autenticul.Gaming.Application.Features.Blog.Queries
{
    /// <summary>
    /// Articole publicate. <see cref="Category"/> poate fi slug-ul unei categorii principale
    /// (toate subcategoriile ei) sau al unei subcategorii. Gol = toate.
    /// </summary>
    public class GetArticlesQuery : IRequest<PagedResult<ArticleSummaryDto>>
    {
        public string? Category { get; set; }
        public string? Sort { get; set; }
        /// <summary>Doar articolele cu eticheta asta (ex: „Trimestrul 2”). Gol = toate.</summary>
        public string? Tag { get; set; }
        public int Skip { get; set; }
        public int Take { get; set; } = 10;
    }

    public class GetArticleBySlugQuery : IRequest<ArticleDto>
    {
        public string Slug { get; set; } = string.Empty;
    }

    public class RegisterArticleViewCommand : IRequest<bool>
    {
        public Guid Id { get; set; }
    }

    public class ArticleQueryHandlers :
        IRequestHandler<GetArticlesQuery, PagedResult<ArticleSummaryDto>>,
        IRequestHandler<GetArticleBySlugQuery, ArticleDto>,
        IRequestHandler<RegisterArticleViewCommand, bool>
    {
        public const int MaxTake = 50;

        private readonly IArticleRepository _articles;
        private readonly ICategoryRepository _categories;

        public ArticleQueryHandlers(IArticleRepository articles, ICategoryRepository categories)
        {
            _articles = articles;
            _categories = categories;
        }

        public async Task<PagedResult<ArticleSummaryDto>> Handle(GetArticlesQuery request, CancellationToken cancellationToken)
        {
            var active = await _categories.GetActiveAsync();
            var activeRootIds = active.Where(c => c.ParentId == null).Select(c => c.Id).ToHashSet();
            // Doar subcategoriile vizibile: active și cu părintele activ.
            var visible = active.Where(c => c.ParentId != null && activeRootIds.Contains(c.ParentId.Value)).ToList();

            List<Guid> ids;
            if (string.IsNullOrWhiteSpace(request.Category))
            {
                ids = visible.Select(c => c.Id).ToList();
            }
            else
            {
                var category = active.FirstOrDefault(c => c.Slug == request.Category)
                    ?? throw new NotFoundException("Categoria", request.Category);

                ids = category.ParentId == null
                    ? visible.Where(c => c.ParentId == category.Id).Select(c => c.Id).ToList()
                    : visible.Where(c => c.Id == category.Id).Select(c => c.Id).ToList();
            }

            if (ids.Count == 0)
            {
                return new PagedResult<ArticleSummaryDto>();
            }

            var sort = string.Equals(request.Sort, "popular", StringComparison.OrdinalIgnoreCase)
                ? ArticleSort.Popular
                : ArticleSort.Recent;

            var (items, total) = await _articles.GetPublishedAsync(
                ids, sort, Math.Max(0, request.Skip), Math.Clamp(request.Take, 1, MaxTake),
                string.IsNullOrWhiteSpace(request.Tag) ? null : request.Tag.Trim());

            return new PagedResult<ArticleSummaryDto>
            {
                Items = items.Select(BlogMapper.ToSummary).ToList(),
                Total = total
            };
        }

        public async Task<ArticleDto> Handle(GetArticleBySlugQuery request, CancellationToken cancellationToken)
        {
            var article = await _articles.GetPublishedBySlugAsync(request.Slug);
            if (article is null || !article.Category.IsActive || article.Category.Parent is { IsActive: false })
            {
                throw new NotFoundException("Articolul", request.Slug);
            }

            return BlogMapper.ToDetail(article);
        }

        public async Task<bool> Handle(RegisterArticleViewCommand request, CancellationToken cancellationToken)
        {
            var updated = await _articles.IncrementViewCountAsync(request.Id);
            if (!updated)
            {
                throw new NotFoundException("Articolul", request.Id);
            }
            return true;
        }
    }
}

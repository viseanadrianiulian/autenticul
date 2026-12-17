using Autenticul.Gaming.Application.Contracts.Persistence;
using Autenticul.Gaming.Application.Exceptions;
using Autenticul.Gaming.Domain.Entities;
using MediatR;

namespace Autenticul.Gaming.Application.Features.Blog.Queries
{
    /// <summary>Arborele categoriilor active: categoriile principale cu subcategoriile lor.</summary>
    public class GetCategoriesQuery : IRequest<List<CategoryDto>> { }

    /// <summary>
    /// O categorie după slug. Pentru o categorie principală întoarce subcategoriile,
    /// fiecare cu cele mai citite <see cref="TopPerChild"/> articole.
    /// </summary>
    public class GetCategoryBySlugQuery : IRequest<CategoryDto>
    {
        public string Slug { get; set; } = string.Empty;
        public int TopPerChild { get; set; } = 2;
    }

    public class CategoryQueryHandlers :
        IRequestHandler<GetCategoriesQuery, List<CategoryDto>>,
        IRequestHandler<GetCategoryBySlugQuery, CategoryDto>
    {
        private readonly ICategoryRepository _categories;
        private readonly IArticleRepository _articles;

        public CategoryQueryHandlers(ICategoryRepository categories, IArticleRepository articles)
        {
            _categories = categories;
            _articles = articles;
        }

        public async Task<List<CategoryDto>> Handle(GetCategoriesQuery request, CancellationToken cancellationToken)
        {
            var all = await _categories.GetActiveAsync();
            var counts = await CountPublishedAsync(all);

            return all
                .Where(c => c.ParentId == null)
                .Select(root => ToDto(root, all, counts))
                .ToList();
        }

        public async Task<CategoryDto> Handle(GetCategoryBySlugQuery request, CancellationToken cancellationToken)
        {
            var all = await _categories.GetActiveAsync();
            var category = all.FirstOrDefault(c => c.Slug == request.Slug)
                ?? throw new NotFoundException("Categoria", request.Slug);

            // O subcategorie a unei categorii inactive nu e vizibilă.
            if (category.ParentId != null && all.All(c => c.Id != category.ParentId))
            {
                throw new NotFoundException("Categoria", request.Slug);
            }

            var counts = await CountPublishedAsync(all);
            var dto = ToDto(category, all, counts);

            var take = Math.Clamp(request.TopPerChild, 0, 10);
            if (take > 0)
            {
                foreach (var child in dto.Children)
                {
                    var (items, _) = await _articles.GetPublishedAsync(new[] { child.Id }, ArticleSort.Popular, 0, take);
                    child.TopArticles = items.Select(BlogMapper.ToSummary).ToList();
                }
            }

            return dto;
        }

        private async Task<Dictionary<Guid, int>> CountPublishedAsync(List<Category> all)
        {
            var counts = new Dictionary<Guid, int>();
            foreach (var c in all.Where(c => c.ParentId != null))
            {
                var (_, total) = await _articles.GetPublishedAsync(new[] { c.Id }, ArticleSort.Recent, 0, 0);
                counts[c.Id] = total;
            }
            return counts;
        }

        private static CategoryDto ToDto(Category c, List<Category> all, Dictionary<Guid, int> counts)
        {
            var parent = c.ParentId is null ? null : all.FirstOrDefault(p => p.Id == c.ParentId);
            var children = all
                .Where(x => x.ParentId == c.Id)
                .OrderBy(x => x.SortOrder)
                .Select(x => ToDto(x, all, counts))
                .ToList();

            return new CategoryDto
            {
                Id = c.Id,
                Name = c.Name,
                Slug = c.Slug,
                Description = c.Description,
                Color = c.Color,
                Icon = c.Icon,
                SortOrder = c.SortOrder,
                ParentName = parent?.Name,
                ParentSlug = parent?.Slug,
                Children = children,
                ArticleCount = children.Count > 0
                    ? children.Sum(x => x.ArticleCount)
                    : counts.GetValueOrDefault(c.Id)
            };
        }
    }
}

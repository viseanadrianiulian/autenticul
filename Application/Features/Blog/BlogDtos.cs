using Autenticul.Gaming.Domain.Entities;

namespace Autenticul.Gaming.Application.Features.Blog
{
    public class CategoryRefDto
    {
        public string Name { get; set; } = string.Empty;
        public string Slug { get; set; } = string.Empty;
        public string Color { get; set; } = string.Empty;
        public string Icon { get; set; } = string.Empty;
        public string? ParentName { get; set; }
        public string? ParentSlug { get; set; }
    }

    public class CategoryDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Slug { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Color { get; set; } = string.Empty;
        public string Icon { get; set; } = string.Empty;
        public int SortOrder { get; set; }
        public string? ParentName { get; set; }
        public string? ParentSlug { get; set; }
        public int ArticleCount { get; set; }
        public List<CategoryDto> Children { get; set; } = new();
        public List<ArticleSummaryDto> TopArticles { get; set; } = new();
    }

    public class ArticleSummaryDto
    {
        public Guid Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Slug { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string ImagePath { get; set; } = string.Empty;
        public int ReadingMinutes { get; set; }
        public int ViewCount { get; set; }
        public DateTime? PublishedDate { get; set; }
        public CategoryRefDto Category { get; set; } = new();
    }

    public class ArticleDto : ArticleSummaryDto
    {
        public string Content { get; set; } = string.Empty;
        public string Author { get; set; } = string.Empty;
        public string ReviewedBy { get; set; } = string.Empty;
        public List<string> Sources { get; set; } = new();
        public string[] Tags { get; set; } = Array.Empty<string>();
        public DateTime? LastModifiedDate { get; set; }
    }

    public class ArticleAdminListItemDto
    {
        public Guid Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Slug { get; set; } = string.Empty;
        public bool IsPublished { get; set; }
        public int ViewCount { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime? LastModifiedDate { get; set; }
        public DateTime? PublishedDate { get; set; }
        public CategoryRefDto Category { get; set; } = new();
    }

    public class ArticleAdminDto
    {
        public Guid? Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Slug { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;
        public string Author { get; set; } = string.Empty;
        public string ReviewedBy { get; set; } = string.Empty;
        public string Sources { get; set; } = string.Empty;
        public string ImagePath { get; set; } = string.Empty;
        public string[] Tags { get; set; } = Array.Empty<string>();
        public Guid CategoryId { get; set; }
        public bool IsPublished { get; set; }
        public int ReadingMinutes { get; set; }
        public int ViewCount { get; set; }
        public DateTime? PublishedDate { get; set; }
        public CategoryRefDto? Category { get; set; }
    }

    public class PagedResult<T>
    {
        public List<T> Items { get; set; } = new();
        public int Total { get; set; }
    }

    public static class BlogMapper
    {
        public static CategoryRefDto ToRef(Category c) => new()
        {
            Name = c.Name,
            Slug = c.Slug,
            Color = c.Color,
            Icon = c.Icon,
            ParentName = c.Parent?.Name,
            ParentSlug = c.Parent?.Slug
        };

        public static T FillSummary<T>(T dto, Article a) where T : ArticleSummaryDto
        {
            dto.Id = a.Id;
            dto.Title = a.Title;
            dto.Slug = a.Slug;
            dto.Description = a.Description;
            dto.ImagePath = a.ImagePath;
            dto.ReadingMinutes = a.ReadingMinutes;
            dto.ViewCount = a.ViewCount;
            dto.PublishedDate = a.PublishedDate;
            dto.Category = a.Category is null ? new CategoryRefDto() : ToRef(a.Category);
            return dto;
        }

        public static ArticleSummaryDto ToSummary(Article a) => FillSummary(new ArticleSummaryDto(), a);

        public static ArticleDto ToDetail(Article a)
        {
            var dto = FillSummary(new ArticleDto(), a);
            dto.Content = a.Content;
            dto.Author = a.Author;
            dto.ReviewedBy = a.ReviewedBy;
            dto.Sources = SplitSources(a.Sources);
            dto.Tags = a.Tags ?? Array.Empty<string>();
            dto.LastModifiedDate = a.LastModifiedDate;
            return dto;
        }

        public static ArticleAdminDto ToAdmin(Article a) => new()
        {
            Id = a.Id,
            Title = a.Title,
            Slug = a.Slug,
            Description = a.Description,
            Content = a.Content,
            Author = a.Author,
            ReviewedBy = a.ReviewedBy,
            Sources = a.Sources,
            ImagePath = a.ImagePath,
            Tags = a.Tags ?? Array.Empty<string>(),
            CategoryId = a.CategoryId,
            IsPublished = a.IsPublished,
            ReadingMinutes = a.ReadingMinutes,
            ViewCount = a.ViewCount,
            PublishedDate = a.PublishedDate,
            Category = a.Category is null ? null : ToRef(a.Category)
        };

        public static ArticleAdminListItemDto ToAdminListItem(Article a) => new()
        {
            Id = a.Id,
            Title = a.Title,
            Slug = a.Slug,
            IsPublished = a.IsPublished,
            ViewCount = a.ViewCount,
            CreatedDate = a.CreatedDate,
            LastModifiedDate = a.LastModifiedDate,
            PublishedDate = a.PublishedDate,
            Category = a.Category is null ? new CategoryRefDto() : ToRef(a.Category)
        };

        public static List<string> SplitSources(string? sources) =>
            (sources ?? string.Empty)
                .Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                .ToList();
    }
}

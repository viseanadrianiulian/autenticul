using Autenticul.Gaming.Domain.Common;

namespace Autenticul.Gaming.Domain.Entities
{
    public class Article : AuditableEntity
    {
        public string Title { get; set; } = string.Empty;
        public string Slug { get; set; } = string.Empty;

        /// <summary>Rezumatul scurt: apare pe carduri și ca meta description.</summary>
        public string Description { get; set; } = string.Empty;

        /// <summary>Conținutul în Markdown.</summary>
        public string Content { get; set; } = string.Empty;

        public string Author { get; set; } = string.Empty;
        public string ReviewedBy { get; set; } = string.Empty;

        /// <summary>Sursele, câte una pe linie.</summary>
        public string Sources { get; set; } = string.Empty;

        public string ImagePath { get; set; } = string.Empty;
        public string[] Tags { get; set; } = Array.Empty<string>();

        public int ReadingMinutes { get; set; }
        public int ViewCount { get; set; }
        public bool IsPublished { get; set; }
        public DateTime? PublishedDate { get; set; }

        /// <summary>Subcategoria articolului.</summary>
        public Guid CategoryId { get; set; }
        public Category Category { get; set; } = null!;
    }
}

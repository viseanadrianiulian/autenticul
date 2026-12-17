using Autenticul.Gaming.Domain.Common;

namespace Autenticul.Gaming.Domain.Entities
{
    /// <summary>
    /// Categorie ierarhică: o categorie principală (ex: Dezvoltare) are subcategorii (ex: Mama și Bebe).
    /// Articolele aparțin întotdeauna unei subcategorii.
    /// </summary>
    public class Category : AuditableEntity
    {
        public string Name { get; set; } = string.Empty;
        public string Slug { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;

        /// <summary>Numele tonului de culoare din frontend (rose, blue, amber, green, violet).</summary>
        public string Color { get; set; } = string.Empty;

        /// <summary>Numele iconiței din frontend (heart, people, coin, chart, balance).</summary>
        public string Icon { get; set; } = string.Empty;

        public int SortOrder { get; set; }

        /// <summary>Doar categoriile active apar pe site. Zonele viitoare stau inactive.</summary>
        public bool IsActive { get; set; } = true;

        public Guid? ParentId { get; set; }
        public Category? Parent { get; set; }
        public ICollection<Category> Children { get; set; } = new List<Category>();
        public ICollection<Article> Articles { get; set; } = new List<Article>();
    }
}

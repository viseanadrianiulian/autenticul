using Autenticul.Gaming.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Autenticul.Gaming.Persistence.Configurations
{
    public class CategoryConfiguration : IEntityTypeConfiguration<Category>
    {
        // Id-uri fixe: le folosesc migrarea (mutarea articolelor vechi) și frontend-ul nu depinde de ele.
        public static readonly Guid DezvoltareId = new("8b1d2c3e-0001-4a5b-9c6d-000000000001");
        public static readonly Guid FirmeId = new("8b1d2c3e-0002-4a5b-9c6d-000000000002");
        public static readonly Guid MamaSiBebeId = new("8b1d2c3e-0101-4a5b-9c6d-000000000101");
        public static readonly Guid ParintiBuniId = new("8b1d2c3e-0102-4a5b-9c6d-000000000102");
        public static readonly Guid EduFinCopiiId = new("8b1d2c3e-0103-4a5b-9c6d-000000000103");
        public static readonly Guid EduFinAdultiId = new("8b1d2c3e-0104-4a5b-9c6d-000000000104");
        public static readonly Guid OmEchilibratId = new("8b1d2c3e-0105-4a5b-9c6d-000000000105");

        private static readonly DateTime SeedDate = new(2026, 12, 1, 0, 0, 0, DateTimeKind.Utc);

        public void Configure(EntityTypeBuilder<Category> builder)
        {
            builder.Property(c => c.Name).HasMaxLength(100).IsRequired();
            builder.Property(c => c.Slug).HasMaxLength(120).IsRequired().HasDefaultValue("");
            builder.Property(c => c.Description).HasMaxLength(400).IsRequired().HasDefaultValue("");
            builder.Property(c => c.Color).HasMaxLength(20).IsRequired().HasDefaultValue("");
            builder.Property(c => c.Icon).HasMaxLength(20).IsRequired().HasDefaultValue("");
            // Fără HasDefaultValue(true): EF ar omite „false” din seed și baza ar pune „true”.
            builder.Property(c => c.IsActive);

            builder.HasOne(c => c.Parent)
                .WithMany(c => c.Children)
                .HasForeignKey(c => c.ParentId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasIndex(c => c.Slug).IsUnique().HasFilter("[Slug] <> ''");

            builder.HasData(
                Seed(DezvoltareId, null, "Dezvoltare", "dezvoltare",
                    "Pentru tine, familia ta și banii voștri. Ghiduri scrise din experiență, verificate, cu surse.",
                    "", "", 1, true),
                Seed(FirmeId, null, "Recomandări Firme", "firme",
                    "Firme verificate după criterii publice.", "", "", 2, false),
                Seed(MamaSiBebeId, DezvoltareId, "Mama și Bebe", "mama-si-bebe",
                    "Sarcina, nașterea și primii 2 ani, din perspectiva mamei.", "rose", "heart", 1, true),
                Seed(ParintiBuniId, DezvoltareId, "Părinți buni", "parinti-buni",
                    "Amândoi părinții, cuplul și legătura cu copilul.", "blue", "people", 2, true),
                Seed(EduFinCopiiId, DezvoltareId, "Educație financiară copii", "educatie-financiara-copii",
                    "Banii explicați pe înțelesul copiilor, pe vârste.", "amber", "coin", 3, true),
                Seed(EduFinAdultiId, DezvoltareId, "Educație financiară adulți", "educatie-financiara-adulti",
                    "Buget, economii, datorii și primii pași spre investiții.", "green", "chart", 4, true),
                Seed(OmEchilibratId, DezvoltareId, "Un om echilibrat", "un-om-echilibrat",
                    "Obiceiuri, emoții, odihnă și relații sănătoase.", "violet", "balance", 5, true)
            );
        }

        private static Category Seed(Guid id, Guid? parentId, string name, string slug, string description,
            string color, string icon, int sortOrder, bool isActive) => new()
        {
            Id = id,
            ParentId = parentId,
            Name = name,
            Slug = slug,
            Description = description,
            Color = color,
            Icon = icon,
            SortOrder = sortOrder,
            IsActive = isActive,
            CreatedDate = SeedDate,
            CreatedBy = "seed"
        };
    }
}

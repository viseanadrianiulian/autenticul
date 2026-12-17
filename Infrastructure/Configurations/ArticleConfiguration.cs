using Autenticul.Gaming.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Autenticul.Gaming.Persistence.Configurations
{
    public class ArticleConfiguration : IEntityTypeConfiguration<Article>
    {
        public void Configure(EntityTypeBuilder<Article> builder)
        {
            builder.Property(a => a.Title).HasMaxLength(200).IsRequired();
            builder.Property(a => a.Slug).HasMaxLength(120).IsRequired();
            // Fără limită în bază: rezumatele vechi pot fi lungi. Limita de 400 e în validator.
            builder.Property(a => a.Description).IsRequired();
            builder.Property(a => a.Content).IsRequired();
            builder.Property(a => a.Author).HasMaxLength(120).IsRequired().HasDefaultValue("");
            builder.Property(a => a.ReviewedBy).HasMaxLength(200).IsRequired().HasDefaultValue("");
            builder.Property(a => a.Sources).IsRequired().HasDefaultValue("");
            builder.Property(a => a.ImagePath).HasMaxLength(500).IsRequired().HasDefaultValue("");

            builder.HasOne(a => a.Category)
                .WithMany(c => c.Articles)
                .HasForeignKey(a => a.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasIndex(a => a.Slug).IsUnique().HasFilter("[Slug] <> ''");
            builder.HasIndex(a => new { a.IsPublished, a.CategoryId, a.PublishedDate });
            builder.HasIndex(a => new { a.IsPublished, a.ViewCount });
        }
    }
}

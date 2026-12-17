using Autenticul.Gaming.Application.Common;
using Autenticul.Gaming.Application.Contracts.Persistence;
using Autenticul.Gaming.Application.Exceptions;
using Autenticul.Gaming.Domain.Entities;
using FluentValidation;
using MediatR;

namespace Autenticul.Gaming.Application.Features.Blog.Admin
{
    public class GetAdminArticlesQuery : IRequest<List<ArticleAdminListItemDto>> { }

    public class GetAdminArticleQuery : IRequest<ArticleAdminDto>
    {
        public Guid Id { get; set; }
    }

    /// <summary>Creează (Id null) sau actualizează un articol.</summary>
    public class SaveArticleCommand : IRequest<ArticleAdminDto>
    {
        public Guid? Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? Slug { get; set; }
        public string Description { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;
        public string Author { get; set; } = string.Empty;
        public string? ReviewedBy { get; set; }
        public string? Sources { get; set; }
        public string? ImagePath { get; set; }
        public string[]? Tags { get; set; }
        public Guid CategoryId { get; set; }
        public bool IsPublished { get; set; }
    }

    public class SaveArticleCommandValidator : AbstractValidator<SaveArticleCommand>
    {
        public SaveArticleCommandValidator()
        {
            RuleFor(x => x.Title).NotEmpty().WithMessage("Titlul este obligatoriu.")
                .MaximumLength(200).WithMessage("Titlul poate avea cel mult 200 de caractere.");
            RuleFor(x => x.Description).NotEmpty().WithMessage("Rezumatul este obligatoriu.")
                .MaximumLength(400).WithMessage("Rezumatul poate avea cel mult 400 de caractere.");
            RuleFor(x => x.Author).NotEmpty().WithMessage("Autorul este obligatoriu.")
                .MaximumLength(120);
            RuleFor(x => x.ReviewedBy).MaximumLength(200);
            RuleFor(x => x.ImagePath).MaximumLength(500);
            RuleFor(x => x.CategoryId).NotEmpty().WithMessage("Alege subcategoria.");
            RuleFor(x => x.Slug)
                .Must(s => string.IsNullOrWhiteSpace(s) || SlugHelper.IsValid(s))
                .WithMessage("Adresa (slug) poate conține doar litere mici fără diacritice, cifre și cratime.");

            // Un articol publicat trebuie să aibă conținut și surse: așa am promis cititorilor.
            When(x => x.IsPublished, () =>
            {
                RuleFor(x => x.Content).NotEmpty().WithMessage("Un articol publicat trebuie să aibă conținut.");
                RuleFor(x => x.Sources).NotEmpty().WithMessage("Un articol publicat trebuie să aibă cel puțin o sursă.");
            });
        }
    }

    public class AdminArticleHandlers :
        IRequestHandler<GetAdminArticlesQuery, List<ArticleAdminListItemDto>>,
        IRequestHandler<GetAdminArticleQuery, ArticleAdminDto>,
        IRequestHandler<SaveArticleCommand, ArticleAdminDto>
    {
        private readonly IArticleRepository _articles;
        private readonly ICategoryRepository _categories;
        private readonly IValidator<SaveArticleCommand> _validator;

        public AdminArticleHandlers(IArticleRepository articles, ICategoryRepository categories, IValidator<SaveArticleCommand> validator)
        {
            _articles = articles;
            _categories = categories;
            _validator = validator;
        }

        public async Task<List<ArticleAdminListItemDto>> Handle(GetAdminArticlesQuery request, CancellationToken cancellationToken)
        {
            var all = await _articles.GetAllWithCategoryAsync();
            return all.Select(BlogMapper.ToAdminListItem).ToList();
        }

        public async Task<ArticleAdminDto> Handle(GetAdminArticleQuery request, CancellationToken cancellationToken)
        {
            var article = await _articles.GetWithCategoryAsync(request.Id)
                ?? throw new NotFoundException("Articolul", request.Id);
            return BlogMapper.ToAdmin(article);
        }

        public async Task<ArticleAdminDto> Handle(SaveArticleCommand request, CancellationToken cancellationToken)
        {
            var validation = await _validator.ValidateAsync(request, cancellationToken);
            if (!validation.IsValid)
            {
                throw new Exceptions.ValidationException(validation);
            }

            // Articolele stau doar în subcategorii (categorii care au părinte).
            var category = await _categories.GetAsync(request.CategoryId);
            if (category is null || category.ParentId is null)
            {
                throw new BadRequestException("Subcategoria aleasă nu există.");
            }

            Article article;
            if (request.Id is { } id)
            {
                article = await _articles.GetAsync(id) ?? throw new NotFoundException("Articolul", id);
            }
            else
            {
                article = new Article { Id = Guid.NewGuid() };
            }

            var slug = string.IsNullOrWhiteSpace(request.Slug) ? SlugHelper.Generate(request.Title) : request.Slug.Trim();
            if (string.IsNullOrEmpty(slug))
            {
                throw new BadRequestException("Din titlu nu se poate face o adresă. Completează adresa (slug) manual.");
            }
            if (await _articles.SlugExistsAsync(slug, request.Id))
            {
                throw new BadRequestException($"Există deja un articol cu adresa „{slug}”. Alege alta.");
            }

            article.Title = request.Title.Trim();
            article.Slug = slug;
            article.Description = request.Description.Trim();
            article.Content = request.Content ?? string.Empty;
            article.Author = request.Author.Trim();
            article.ReviewedBy = request.ReviewedBy?.Trim() ?? string.Empty;
            article.Sources = NormalizeSources(request.Sources);
            article.ImagePath = request.ImagePath?.Trim() ?? string.Empty;
            article.Tags = (request.Tags ?? Array.Empty<string>())
                .Select(t => t.Trim()).Where(t => t.Length > 0).Distinct().ToArray();
            article.CategoryId = category.Id;
            article.ReadingMinutes = SlugHelper.EstimateReadingMinutes(article.Content);

            // Data publicării se pune la prima publicare și rămâne la republicare.
            if (request.IsPublished && !article.IsPublished && article.PublishedDate is null)
            {
                article.PublishedDate = DateTime.UtcNow;
            }
            article.IsPublished = request.IsPublished;

            if (request.Id is null)
            {
                await _articles.AddAsync(article);
            }
            else
            {
                await _articles.UpdateAsync(article);
            }

            var saved = await _articles.GetWithCategoryAsync(article.Id);
            return BlogMapper.ToAdmin(saved!);
        }

        private static string NormalizeSources(string? sources) =>
            string.Join('\n', BlogMapper.SplitSources(sources?.Replace("\r", string.Empty)));
    }
}

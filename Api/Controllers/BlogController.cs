using Autenticul.Gaming.Application.Features.Blog;
using Autenticul.Gaming.Application.Features.Blog.Queries;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Autenticul.Gaming.Api.Controllers
{
    /// <summary>Endpoint-urile publice ale zonei de conținut.</summary>
    [ApiController]
    [Route("api/blog")]
    public class BlogController : ControllerBase
    {
        private readonly IMediator _mediator;

        public BlogController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet("categories")]
        public Task<List<CategoryDto>> GetCategories() =>
            _mediator.Send(new GetCategoriesQuery());

        [HttpGet("categories/{slug}")]
        public Task<CategoryDto> GetCategory(string slug, [FromQuery] int top = 2) =>
            _mediator.Send(new GetCategoryBySlugQuery { Slug = slug, TopPerChild = top });

        [HttpGet("articles")]
        public Task<PagedResult<ArticleSummaryDto>> GetArticles(
            [FromQuery] string? category,
            [FromQuery] string? sort,
            [FromQuery] string? tag,
            [FromQuery] int skip = 0,
            [FromQuery] int take = 10) =>
            _mediator.Send(new GetArticlesQuery { Category = category, Sort = sort, Tag = tag, Skip = skip, Take = take });

        [HttpGet("articles/{slug}")]
        public Task<ArticleDto> GetArticle(string slug) =>
            _mediator.Send(new GetArticleBySlugQuery { Slug = slug });

        [HttpPost("articles/{id:guid}/view")]
        public async Task<IActionResult> RegisterView(Guid id)
        {
            await _mediator.Send(new RegisterArticleViewCommand { Id = id });
            return NoContent();
        }
    }
}

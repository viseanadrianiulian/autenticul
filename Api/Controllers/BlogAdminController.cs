using Autenticul.Gaming.Application.Features.Blog;
using Autenticul.Gaming.Application.Features.Blog.Admin;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Autenticul.Gaming.Api.Controllers
{
    /// <summary>Administrarea articolelor. Doar pentru utilizatorii cu IsAdmin.</summary>
    [ApiController]
    [Route("api/blog/admin")]
    [Authorize(Policy = StartupExtensions.AdminPolicy)]
    public class BlogAdminController : ControllerBase
    {
        private readonly IMediator _mediator;

        public BlogAdminController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet("articles")]
        public Task<List<ArticleAdminListItemDto>> GetArticles() =>
            _mediator.Send(new GetAdminArticlesQuery());

        [HttpGet("articles/{id:guid}")]
        public Task<ArticleAdminDto> GetArticle(Guid id) =>
            _mediator.Send(new GetAdminArticleQuery { Id = id });

        [HttpPost("articles")]
        public async Task<ActionResult<ArticleAdminDto>> CreateArticle([FromBody] SaveArticleCommand command)
        {
            command.Id = null;
            var saved = await _mediator.Send(command);
            return CreatedAtAction(nameof(GetArticle), new { id = saved.Id }, saved);
        }

        [HttpPut("articles/{id:guid}")]
        public Task<ArticleAdminDto> UpdateArticle(Guid id, [FromBody] SaveArticleCommand command)
        {
            command.Id = id;
            return _mediator.Send(command);
        }
    }
}

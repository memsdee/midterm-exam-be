using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MediatR;
using blog.Models;

namespace blog.Features.Post.GetPosts
{
    [Route("api/post")]
    [ApiController]
    public class GetPostsController : ControllerBase
    {
        private readonly IMediator _mediator;
        public GetPostsController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        [Tags("Post")]
        public async Task<IActionResult> GetPosts(CancellationToken cancellationToken)
        {
            var x = await _mediator.Send(new GetPostsQuery(), cancellationToken);
            return Ok(x);
        }
    }
}

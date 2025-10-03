using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MediatR;
using Microsoft.AspNetCore.Authorization;

namespace blog.Features.Post.CreatePost
{
    [Route("api/posts")]
    [ApiController]
    public class CreatePostController : ControllerBase
    {
        private readonly IMediator _mediator;

        public CreatePostController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost]
        [Tags("Post")]
        [Authorize(Roles = "admin,user")]
        public async Task<IActionResult> CreatePost([FromBody] CreatePostCommand request, CancellationToken cancellationToken)
        {
            var x = await _mediator.Send(request, cancellationToken);
            return Ok(x);
        }
    }
}

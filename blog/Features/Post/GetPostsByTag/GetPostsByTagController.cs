using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace blog.Features.Post.GetPostsByTag
{
    [Route("api/post")]
    [ApiController]
    public class GetPostsByTagController : ControllerBase
    {
        private readonly IMediator _mediator;

        public GetPostsByTagController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet("by-tag/{tagName}")]
        [Tags("Post")]
        [Authorize(Roles = "admin,user")]
        public async Task<IActionResult> GetPostsByTag(string tagName ,CancellationToken cancellationToken)
        {
            var request = new GetPostsByTagQuery { TagName = tagName };
            var x = await _mediator.Send(request, cancellationToken);
            return Ok(x);
        }
    }
}

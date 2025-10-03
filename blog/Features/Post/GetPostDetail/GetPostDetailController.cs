using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MediatR;

namespace blog.Features.Post.GetPostDetail
{
    [Route("api/posts")]
    [ApiController]
    public class GetPostDetailController : ControllerBase
    {
        private readonly IMediator _mediator;

        public GetPostDetailController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet("{id}")]
        [Tags("Post")]
        public async Task<IActionResult> GetPostDetail([FromRoute] int id, CancellationToken cancellationToken)
        {
            var query = new GetPostDetailQuery { Id = id };
            var x = await _mediator.Send(query, cancellationToken);
            return Ok(x);
        }
    }
}

using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MediatR;
using Microsoft.AspNetCore.Authorization;

namespace blog.Features.Post.DeletePost
{
    [Route("api/post")]
    [ApiController]
    public class DeletePostController : ControllerBase
    {
        private readonly IMediator _mediator;
        public DeletePostController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpDelete("{id}")]
        [Tags("Post")]
        [Authorize(Roles = "admin,user")]
        public async Task<IActionResult> DeletePost([FromRoute] int id, CancellationToken cancellationToken)
        {
            var request = new DeletePostCommand { Id = id };
            var x = await _mediator.Send(request, cancellationToken);
            return Ok(x);
        }
    }
}

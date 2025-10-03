using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MediatR;
using Microsoft.AspNetCore.Authorization;

namespace blog.Features.Post.UpdatePost
{
    [Route("api/post")]
    [ApiController]
    public class UpdatePostController : ControllerBase
    {
        private readonly IMediator _mediator;
        public UpdatePostController(IMediator mediator)
        {
            _mediator = mediator;
        }
        [HttpPut("{id}")]
        [Tags("Post")]
        [Authorize(Roles = "admin,user")]
        public async Task<IActionResult> UpdatePost(int id, UpdatePostCommand request, CancellationToken cancellationToken)
        {
            request.Id = id;
            var x = await _mediator.Send(request);
            return Ok(x);
        }
    }
}

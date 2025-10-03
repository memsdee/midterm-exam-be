using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MediatR;
using Microsoft.AspNetCore.Authorization;

namespace blog.Features.Tag.GetTags
{
    [Route("api/tag")]
    [ApiController]
    public class GetTagsController : ControllerBase
    {
        private readonly IMediator _mediator;

        public GetTagsController(IMediator mediator) 
        {
            _mediator = mediator;
        }

        [HttpGet]
        [Tags("Tag")]
        [Authorize(Roles = "admin,user")]
        public async Task<IActionResult> GetTags(CancellationToken cancellationToken)
        {
            var x = await _mediator.Send(new GetTagsQuery(), cancellationToken);
            return Ok(x);
        }
    }
}

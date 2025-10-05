using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using blog.Features.Tag.GetTags;

namespace blog.Features.Tag
{
    [Route("api/tag")]
    [ApiController]
    public class TagController : ControllerBase
    {
        private readonly IMediator _mediator;

        public TagController(IMediator mediator) 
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

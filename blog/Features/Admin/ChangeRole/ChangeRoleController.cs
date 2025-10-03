using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MediatR;
using Microsoft.AspNetCore.Authorization;

namespace blog.Features.Admin.ChangeRole
{
    [Route("api/admin")]
    [ApiController]
    public class ChangeRoleController : ControllerBase
    {
        private readonly IMediator _mediator;

        public ChangeRoleController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost("change-role")]
        [Tags("Admin")]
        [Authorize(Policy = "admin")]
        public async Task<IActionResult> ChangeRole([FromBody] ChangeRoleCommand request, CancellationToken cancellationToken)
        {
           var x = await _mediator.Send(request, cancellationToken);
           return Ok(x);
        }
    }
}

using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using blog.Features.Admin.ChangeRole;

namespace blog.Features.Admin
{
    [Route("api/admin")]
    [ApiController]
    public class AdminController : ControllerBase
    {
        private readonly IMediator _mediator;

        public AdminController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost("change-role")]
        [Authorize(Policy = "admin")]
        public async Task<IActionResult> ChangeRole([FromBody] ChangeRoleCommand request, CancellationToken cancellationToken)
        {
           var x = await _mediator.Send(request, cancellationToken);
           return Ok(x);
        }
    }
}

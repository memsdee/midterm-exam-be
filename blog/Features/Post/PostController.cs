using blog.Features.Post.CreatePost;
using blog.Features.Post.DeletePost;
using blog.Features.Post.GetPostDetail;
using blog.Features.Post.GetPosts;
using blog.Features.Post.GetPostsByTag;
using blog.Features.Post.UpdatePost;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace blog.Features.Post
{
    [Route("api/posts")]
    [ApiController]
    public class PostController : ControllerBase
    {
        private readonly IMediator _mediator;

        public PostController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost]
        [Authorize(Roles = "admin,user")]
        public async Task<IActionResult> CreatePost([FromBody] CreatePostCommand request, CancellationToken cancellationToken)
        {
            var x = await _mediator.Send(request, cancellationToken);
            return Ok(x);
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "admin,user")]
        public async Task<IActionResult> DeletePost([FromRoute] int id, CancellationToken cancellationToken)
        {
            var request = new DeletePostCommand { Id = id };
            var x = await _mediator.Send(request, cancellationToken);
            return Ok(x);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetPostDetail([FromRoute] int id, CancellationToken cancellationToken)
        {
            var query = new GetPostDetailQuery { Id = id };
            var x = await _mediator.Send(query, cancellationToken);
            return Ok(x);
        }

        [HttpGet]
        public async Task<IActionResult> GetPosts(CancellationToken cancellationToken)
        {
            var x = await _mediator.Send(new GetPostsQuery(), cancellationToken);
            return Ok(x);
        }

        [HttpGet("by-tag/{tagName}")]
        [Authorize(Roles = "admin,user")]
        public async Task<IActionResult> GetPostsByTag(string tagName, CancellationToken cancellationToken)
        {
            var request = new GetPostsByTagQuery { TagName = tagName };
            var x = await _mediator.Send(request, cancellationToken);
            return Ok(x);
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "admin,user")]
        public async Task<IActionResult> UpdatePost(int id, UpdatePostCommand request, CancellationToken cancellationToken)
        {
            request.Id = id;
            var x = await _mediator.Send(request);
            return Ok(x);
        }

    }
}

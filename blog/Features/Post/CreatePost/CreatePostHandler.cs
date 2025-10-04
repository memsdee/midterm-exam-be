using blog.Common.Utils;
using blog.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace blog.Features.Post.CreatePost
{
    public class CreatePostHandler : IRequestHandler<CreatePostCommand, BaseResponse>
    {
        private readonly blogContext _dbContext;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public CreatePostHandler(blogContext dbContext, IHttpContextAccessor httpContextAccessor)
        {
            _dbContext = dbContext;
            _httpContextAccessor = httpContextAccessor;
        }

        public async Task<BaseResponse> Handle(CreatePostCommand request, CancellationToken cancellationToken)
        {
            var newPost = new blog.Models.Post
            {
                Title = request.Title,
                Content = request.Content,
                PublishedDate = DateTime.UtcNow,
                AuthorId = _httpContextAccessor.HttpContext.User.FindFirstValue(ClaimTypes.NameIdentifier)
            };

           var validListTag =  request.Tags?.Distinct().Where(p=> !string.IsNullOrWhiteSpace(p)).ToList();

            if (validListTag != null )
            {
                foreach (var i in validListTag)
                {
                    var tag = await _dbContext.Tags.FirstOrDefaultAsync(o => o.Name == i, cancellationToken);
                    if (tag == null)
                    {
                        tag = new blog.Models.Tag { Name = i };
                        _dbContext.Tags.Add(tag);
                    }

                    newPost.PostTags.Add(new PostTag
                    {
                        Post = newPost,
                        Tag = tag
                    });
                }
            }
            _dbContext.Posts.Add(newPost);
            await _dbContext.SaveChangesAsync(cancellationToken);

            return new BaseResponse { Success = true};
        }
    }
}

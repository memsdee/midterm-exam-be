    using MediatR;
    using blog.Common.Utils;
    using blog.Models;
    using Microsoft.EntityFrameworkCore;
    using System.Security.Claims;

    namespace blog.Features.Post.UpdatePost
    {
        public class UpdatePostHandler : IRequestHandler<UpdatePostCommand, BaseResponse>
        {
            private readonly blogContext _dbContext;
            private readonly IHttpContextAccessor _httpContextAccessor;

            public UpdatePostHandler(blogContext dbContext, IHttpContextAccessor httpContextAccessor)
            {
                _dbContext = dbContext;
                _httpContextAccessor = httpContextAccessor;
            }

            public async Task<BaseResponse> Handle(UpdatePostCommand request, CancellationToken cancellationToken)
            {
                var post = await _dbContext.Posts.Include(p=>p.PostTags).ThenInclude(p=>p.Tag).FirstOrDefaultAsync(p=>p.Id==request.Id,cancellationToken);
                if (post == null) return new BaseResponse { Message = "Không có bài viết hợp lệ" };
            
                if((request.Tags==null) && string.IsNullOrWhiteSpace(request.Title) && string.IsNullOrWhiteSpace(request.Content))
                    return new BaseResponse { Message = "Hãy kiểm tra dữ liệu" };

                if (post.AuthorId!= _httpContextAccessor.HttpContext.User.FindFirstValue(ClaimTypes.NameIdentifier)) return new BaseResponse { Message = "Bạn không có quyền sửa bài viết này" };

                if (!string.IsNullOrWhiteSpace(request.Content)) post.Content = request.Content;
                if (!string.IsNullOrWhiteSpace(request.Title)) post.Title = request.Title;
                post.PublishedDate = DateTime.UtcNow;

                var validListTag = request.Tags?.Distinct().Where(p => !string.IsNullOrWhiteSpace(p)).ToList();

                if (validListTag == null) { }
                else if(!validListTag.Any()) _dbContext.PostTags.RemoveRange(post.PostTags);
                else
                {
                _dbContext.PostTags.RemoveRange(post.PostTags);
                foreach (var i in validListTag)
                    {
                        var tag = await _dbContext.Tags.FirstOrDefaultAsync(o => o.Name == i, cancellationToken);
                        if (tag == null)
                        {
                            tag = new blog.Models.Tag { Name = i };
                            _dbContext.Tags.Add(tag);
                        }

                        post.PostTags.Add(new PostTag
                        {
                            Post = post,
                            Tag = tag
                        });
                    }
                }

                await _dbContext.SaveChangesAsync(cancellationToken);

                return new BaseResponse{Success = true};
            }
        }
    }

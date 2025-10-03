using blog.Common.Utils;
using MediatR;
using blog.Models;
using System.Security.Claims;

namespace blog.Features.Post.DeletePost
{
    public class DeletePostHandler : IRequestHandler<DeletePostCommand, BaseResponse>
    {
        private readonly blogContext _dbContext;
        private readonly IHttpContextAccessor _httpContextAccessor;
        public DeletePostHandler(blogContext dbContext, IHttpContextAccessor httpContextAccessor)
        {
            _dbContext = dbContext;
            _httpContextAccessor = httpContextAccessor;
        }
        public async Task<BaseResponse> Handle(DeletePostCommand request, CancellationToken cancellationToken)
        {
            var post = await _dbContext.Posts.FindAsync(request.Id);
            if (post == null) return new BaseResponse { Message = "Không có bài viết hợp lệ" };
            
            if(_httpContextAccessor.HttpContext.User.FindFirstValue(ClaimTypes.Role) != "admin" && post.AuthorId != _httpContextAccessor.HttpContext.User.FindFirstValue(ClaimTypes.NameIdentifier)) return new BaseResponse { Message = "Bạn không có quyền xóa bài viết này" };
            
            _dbContext.Posts.Remove(post);
            await _dbContext.SaveChangesAsync(cancellationToken);
            return new BaseResponse { Success = true};
        }
    }
}

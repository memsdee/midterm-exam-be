using blog.Common.Utils;
using blog.Features.Posts.GetPost;
using MediatR;
using blog.Models;
using Microsoft.EntityFrameworkCore;

namespace blog.Features.Post.GetPosts
{
    public class GetPostsHandler : IRequestHandler<GetPostsQuery, BaseResponse<List<GetPostsResponse>>>
    {
        private readonly blogContext _dbContext;

        public GetPostsHandler(blogContext context)
        {
            _dbContext = context;
        }

        public async Task<BaseResponse<List<GetPostsResponse>>> Handle(GetPostsQuery request, CancellationToken cancellationToken)
        {
            var posts = await _dbContext.Posts.Include(p=>p.Author).ToListAsync(cancellationToken);
            if(!posts.Any()) return new BaseResponse<List<GetPostsResponse>> { Message = "Không có bài viết nào" };

            var response = posts.Select(o=> new GetPostsResponse
            {
                Id = o.Id,
                Title = o.Title,
                AuthorName = o.Author.UserName,
            }).ToList();

            return new BaseResponse<List<GetPostsResponse>>
            {
                Success = true,
                Data = response
            };
        }
    }
}

using MediatR;
using blog.Common.Utils;
using blog.Models;
using Microsoft.EntityFrameworkCore;

namespace blog.Features.Post.GetPostDetail
{
    public class GetPostDetailHandler :  IRequestHandler<GetPostDetailQuery, BaseResponse<GetPostDetailResponse>>
    {
        private readonly blogContext _dbContext;

        public GetPostDetailHandler(blogContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<BaseResponse<GetPostDetailResponse>> Handle(GetPostDetailQuery request, CancellationToken cancellationToken)
        {
            var post = await _dbContext.Posts.Include(p => p.Author).Include(p=>p.PostTags).ThenInclude(p=>p.Tag).FirstOrDefaultAsync(p=>p.Id==request.Id,cancellationToken);
            if (post == null) return new BaseResponse<GetPostDetailResponse> { Message = "Không có bài viết hợp lệ" };
           
            var response = new GetPostDetailResponse
            {
                Id = post.Id,
                Title = post.Title,
                Content = post.Content,
                PublishedDate = post.PublishedDate,
                AuthorName = post.Author.UserName,
                PostTags = post.PostTags.Select(o => o.Tag.Name).ToList()
            };
            
            return new BaseResponse<GetPostDetailResponse>
            {
                Success = true,
                Data = response
            };
        }
    }
}

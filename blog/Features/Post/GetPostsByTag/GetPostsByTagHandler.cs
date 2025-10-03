using MediatR;
using blog.Common.Utils;
using blog.Models;
using Microsoft.EntityFrameworkCore;

namespace blog.Features.Post.GetPostsByTag
{
    public class GetPostsByTagHandler : IRequestHandler<GetPostsByTagQuery, BaseResponse<List<GetPostsByTagResponse>>>
    {
        private readonly blogContext _dbContext;
        public GetPostsByTagHandler(blogContext dbContext)
        {
            _dbContext = dbContext;
        }
        public async Task<BaseResponse<List<GetPostsByTagResponse>>> Handle(GetPostsByTagQuery request, CancellationToken cancellationToken)
        {
            var posts = await _dbContext.PostTags.Include(P=>P.Post).ThenInclude(p=>p.Author).Where(p=>p.Tag.Name==request.TagName).Select(p=>p.Post).ToArrayAsync();
            if (!posts.Any()) return new BaseResponse<List<GetPostsByTagResponse>> { Message = "Không có post phù hợp" };

            return new BaseResponse<List<GetPostsByTagResponse>>()
            {
                Success = true,
                Data = posts.Select(p => new GetPostsByTagResponse
                {
                    Id = p.Id,
                    Title = p.Title,
                    PublishedDate = p.PublishedDate,
                    AuthorName = p.Author.UserName,
                    Content = p.Content,
                }).ToList()

            };
        }
    }
}

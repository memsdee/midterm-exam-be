using MediatR;
using blog.Common.Utils;
using blog.Models;

namespace blog.Features.Tag.GetTags
{
    public class GetTagsHandler : IRequestHandler<GetTagsQuery, BaseResponse<GetTagsResponse>>
    {
        private readonly blogContext _dbContext;

        public GetTagsHandler(blogContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<BaseResponse<GetTagsResponse>> Handle(GetTagsQuery request, CancellationToken cancellationToken)
        {
            var tags = _dbContext.Tags.Select(o => o.Name).ToList();
            if(!tags.Any()) return new BaseResponse<GetTagsResponse> { Message = "Không có tag hợp lệ" };

            return new BaseResponse<GetTagsResponse>
            {
                Success = true,
                Data = new GetTagsResponse
                {
                    Tags = tags
                }
            };
        }
    }
}

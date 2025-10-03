using blog.Common.Utils;
using MediatR;

namespace blog.Features.Tag.GetTags
{
    public class GetTagsQuery : IRequest<BaseResponse<GetTagsResponse>>
    {
    }
}

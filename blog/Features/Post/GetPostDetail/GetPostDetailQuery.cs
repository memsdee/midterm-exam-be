using blog.Common.Utils;
using MediatR;
using System.ComponentModel.DataAnnotations;

namespace blog.Features.Post.GetPostDetail
{
    public class GetPostDetailQuery : IRequest<BaseResponse<GetPostDetailResponse>>
    {
        public int Id { get; set; }
    }
}

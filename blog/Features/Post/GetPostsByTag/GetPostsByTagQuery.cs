using blog.Common.Utils;
using MediatR;
using System.ComponentModel.DataAnnotations;

namespace blog.Features.Post.GetPostsByTag
{
    public class GetPostsByTagQuery : IRequest<BaseResponse<List<GetPostsByTagResponse>>>
    {
        public string TagName { get; set; } = string.Empty;
    }
}

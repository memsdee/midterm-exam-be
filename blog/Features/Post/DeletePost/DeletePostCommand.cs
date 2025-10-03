using MediatR;
using blog.Common.Utils;
using System.ComponentModel.DataAnnotations;

namespace blog.Features.Post.DeletePost
{
    public class DeletePostCommand : IRequest<BaseResponse>
    {
        public int Id { get; set; }
    }
}

using blog.Common.Utils;
using MediatR;
using System.ComponentModel.DataAnnotations;

namespace blog.Features.Post.CreatePost
{
    public class CreatePostCommand : IRequest<BaseResponse>
    {
        [Required(ErrorMessage = "Title không để trống")]
        [MinLength (2, ErrorMessage = "Title phải từ 1 ký tự")]
        public string Title { get; set; } = string.Empty;
        
        [Required(ErrorMessage = "Content không để trống")]
        [MinLength (10, ErrorMessage = "Content phải từ 9 ký tự")]
        public string Content { get; set; } = string.Empty;
        public List<string>? Tags { get; set; }
    }
}

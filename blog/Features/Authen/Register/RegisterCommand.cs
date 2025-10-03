using blog.Common.Utils;
using MediatR;
using System.ComponentModel.DataAnnotations;

namespace blog.Features.Authen.Register
{
    public class RegisterCommand : IRequest<BaseResponse>
    {
        [Required(ErrorMessage = "UserName đang trống")]
        [StringLength(50, MinimumLength = 3, ErrorMessage = "Độ dài tên từ 3-50 ký tự")]
        public string UserName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email đang trống")]
        [EmailAddress(ErrorMessage = "Định dạng email không hợp lệ")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Pass đang trống")]
        public string Password { get; set; } = string.Empty;
    }
}

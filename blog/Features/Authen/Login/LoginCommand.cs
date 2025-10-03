using blog.Common.Utils;
using MediatR;
using System.ComponentModel.DataAnnotations;

namespace blog.Features.Authen.Login
{
    public class LoginCommand : IRequest<BaseResponse<LoginResponse>>
    {
        [Required(ErrorMessage = "Email không để trống")]
        [EmailAddress(ErrorMessage = "Định dạng email không hợp lệ")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Mật khẩu không để trống")]
        public string Pass { get; set; } = string.Empty;
    }
}

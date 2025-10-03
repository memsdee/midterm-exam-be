using System.ComponentModel.DataAnnotations;
using MediatR;
using blog.Common.Utils;

namespace blog.Features.Admin.ChangeRole
{
    public class ChangeRoleCommand : IRequest<BaseResponse>
    {
        [Required(ErrorMessage = "UserId không để trống")]
        public string UserId { get; set; } = string.Empty;

        [Required(ErrorMessage = "Role không để trống")]
        [RegularExpression("^(admin|user)$", ErrorMessage = "Role không hợp lệ")]
        public string Role { get; set; } = string.Empty;
    }
}

using blog.Common.Utils;
using blog.Features.Author.Access;
using MediatR;
using Microsoft.AspNetCore.Authentication.BearerToken;
using System.ComponentModel.DataAnnotations;

namespace blog.Features.Author.Acess
{
    public class AccessCommand : IRequest<BaseResponse<AccessResponse>>
    {
        [Required(ErrorMessage = "IdAccount đang trống")]
        public string IdAccount { get; set; } = string.Empty;

        [Required(ErrorMessage = "Role đang trống")]
        public string Role { get; set; } = string.Empty;
    }
}

using blog.Common.Utils;
using MediatR;
using System.ComponentModel.DataAnnotations;

namespace blog.Features.Author.Refresh
{
    public class RefreshCommand : IRequest<BaseResponse>
    {
        [Required(ErrorMessage = "IdAccount đang trống")]
        public string IdAccount { get; set; } = string.Empty;

        [Required(ErrorMessage = "role đang trống")]
        public string Role { get; set; } = string.Empty;
    }
}

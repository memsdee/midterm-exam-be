using MediatR;
using blog.Common.Utils;
using System.Text.Json.Serialization;

namespace blog.Features.Post.UpdatePost
{
    public class UpdatePostCommand : IRequest<BaseResponse>
    {
        [JsonIgnore]
        public int Id { get; set; }
        public string? Title { get; set; }
        public string? Content { get; set; }
        public List<string>? Tags { get; set; }
    }
}

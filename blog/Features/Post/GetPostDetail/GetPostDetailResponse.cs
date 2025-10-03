using blog.Models;
using Microsoft.AspNetCore.Identity;

namespace blog.Features.Post.GetPostDetail
{
    public class GetPostDetailResponse
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;
        public DateTime PublishedDate { get; set; }
        public string AuthorName { get; set; } = string.Empty;
        public List<string> PostTags { get; set; } = new List<string>();
    }
}

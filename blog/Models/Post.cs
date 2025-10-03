using Microsoft.AspNetCore.Identity;

namespace blog.Models
{
    public class Post
    {
        public int Id { get; set; }
        public string Title { get; set; } = null!;
        public string Content { get; set; } = null!;
        public DateTime PublishedDate { get; set; }
        public string AuthorId { get; set; } = null!;
        public IdentityUser Author { get; set; } = null!;
        public ICollection<PostTag> PostTags { get; set; } = new List<PostTag>();
    }
}

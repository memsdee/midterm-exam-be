namespace blog.Features.Post.GetPostsByTag
{
    public class GetPostsByTagResponse
    {
        public int Id { get; set; }
        public string Title { get; set; } = null!;
        public DateTime PublishedDate { get; set; }
        public string AuthorName { get; set; } = null!;
        public string Content { get; set; } = null!;
    }
}

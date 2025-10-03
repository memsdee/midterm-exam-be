using blog.Common.Utils;
using blog.Features.Posts.GetPost;
using MediatR;

namespace blog.Features.Post.GetPosts
{
    public class GetPostsQuery : IRequest<BaseResponse<List<GetPostsResponse>>>
    {
    }
}

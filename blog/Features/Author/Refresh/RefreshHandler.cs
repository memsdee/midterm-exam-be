using blog.Common.Utils;
using blog.Models;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace blog.Features.Author.Refresh
{
    public class RefreshHandler : IRequestHandler<RefreshCommand, BaseResponse>
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly UserManager<IdentityUser> _userManager;

        public RefreshHandler(IHttpContextAccessor httpContextAccessor, UserManager<IdentityUser> userManager)
        {
            _httpContextAccessor = httpContextAccessor;
            _userManager = userManager;
        }

        public async Task<BaseResponse> Handle(RefreshCommand request, CancellationToken cancellationToken)
        {
            var refreshToken = Guid.NewGuid().ToString().ToLower();
            var hashRefreshToken = Hash.GetHash(refreshToken);

            var user = await _userManager.FindByIdAsync(request.IdAccount);
            if (user == null) return new BaseResponse { Message = "Tài khoản không tồn tại" };

            await _userManager.SetAuthenticationTokenAsync(user, "default", "RefreshToken", hashRefreshToken);


            var cookieOptions = new CookieOptions
            {
                Expires = DateTime.UtcNow.AddDays(7),
                HttpOnly = true,
                Secure = true,
                SameSite = SameSiteMode.Lax,
                Path = "/"
            };

            _httpContextAccessor.HttpContext.Response.Cookies.Append("refreshToken", refreshToken, cookieOptions);

            return new BaseResponse { Success = true };
        }
    }
}

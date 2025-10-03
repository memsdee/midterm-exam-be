using blog.Common.Utils;
using MediatR;
using Microsoft.AspNetCore.Identity;
using System.Security.Claims;

namespace blog.Features.Admin.ChangeRole
{
    public class ChangeRoleHandler : IRequestHandler<ChangeRoleCommand, BaseResponse>
    {
        private readonly UserManager<IdentityUser> _userManager;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public ChangeRoleHandler(UserManager<IdentityUser> userManager, IHttpContextAccessor httpContextAccessor)
        {
            _userManager = userManager;
            _httpContextAccessor = httpContextAccessor;
        }

        public async Task<BaseResponse> Handle(ChangeRoleCommand request, CancellationToken cancellationToken)
        {
            var account = await _userManager.FindByIdAsync(request.UserId);
            if (account == null) return new BaseResponse { Message = "Tài khoản không tồn tại" };
           
            var currentRole = await _userManager.GetRolesAsync(account);
            if (currentRole.Any()) await _userManager.RemoveFromRolesAsync(account,currentRole);
            await _userManager.AddToRoleAsync(account, request.Role);

            return new BaseResponse { Success = true };
        }
    }
}

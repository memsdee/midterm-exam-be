using blog.Common.Utils;
using blog.Features.Author.Acess;
using blog.Features.Author.Refresh;
using blog.Models;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System.Data;

namespace blog.Features.Authen.Login
{
    public class LoginHandler : IRequestHandler<LoginCommand, BaseResponse<LoginResponse>>
    {
        private readonly IMediator _mediator;
        private readonly UserManager<IdentityUser> _userManager;
        private readonly SignInManager<IdentityUser> _signInManager;

        public LoginHandler(IMediator mediator, UserManager<IdentityUser> userManager, SignInManager<IdentityUser> signInManager)
        {
            _mediator = mediator;
            _userManager = userManager;
            _signInManager = signInManager;
        }

        public async Task<BaseResponse<LoginResponse>> Handle(LoginCommand request, CancellationToken cancellationToken)
        {
            var account = await _userManager.FindByEmailAsync(request.Email);
            if (account == null) return new BaseResponse<LoginResponse> { Message = "Email không đúng hoặc chưa được đăng ký" };

            var accountPass = await _signInManager.CheckPasswordSignInAsync(account, request.Pass, false);
            if (!accountPass.Succeeded) return new BaseResponse<LoginResponse> { Message = "Mật khẩu sai" };

            var roles = await _userManager.GetRolesAsync(account);
            var role = roles.FirstOrDefault();

            var access = await _mediator.Send(new AccessCommand
            {
                Role = role,
                IdAccount = account.Id,
            });

            var refresh = await _mediator.Send(new RefreshCommand
            {
                Role = role,
                IdAccount = account.Id,
            });

            return new BaseResponse<LoginResponse>()
            {
                Success = true,
                Data = new LoginResponse
                {
                    Token = access.Data.Token,
                }
            };
        }
    }
}

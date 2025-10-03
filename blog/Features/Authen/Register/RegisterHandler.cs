using blog.Common.Utils;
using blog.Models;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace blog.Features.Authen.Register
{
        public class RegisterHandler : IRequestHandler<RegisterCommand, BaseResponse>
        {
            private readonly UserManager<IdentityUser> _userManager;

        public RegisterHandler(UserManager<IdentityUser> userManager)
            {
                _userManager = userManager;
            }

            public async Task<BaseResponse> Handle(RegisterCommand request, CancellationToken cancellationToken)
            {
                var account = await _userManager.Users.FirstOrDefaultAsync(o => o.Email == request.Email);
                if (account != null)
                    return new BaseResponse { Message = "Email đã được đăng ký cho 1 tài khoản khác" };

                var user = new IdentityUser
                {
                    UserName = request.UserName,
                    Email = request.Email,
                };
                
                var result = await _userManager.CreateAsync(user, request.Password);

                await _userManager.AddToRoleAsync(user, "user");

                return new BaseResponse { Success = true};
            }
        }
    }
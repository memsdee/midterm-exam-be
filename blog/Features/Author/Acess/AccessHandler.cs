using blog.Common.Configuration;
using blog.Common.Utils;
using blog.Features.Author.Access;
using MediatR;
using MediatR.Wrappers;
using Microsoft.AspNetCore.Authentication.BearerToken;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace blog.Features.Author.Acess
{
    public class AccessHandler : IRequestHandler<AccessCommand, BaseResponse<AccessResponse>>
    {
        private readonly JwtSettings _jwtSettings;

        public AccessHandler(IOptions<JwtSettings> jwtSettings)
        {
            _jwtSettings = jwtSettings.Value;
        }

        public async Task<BaseResponse<AccessResponse>> Handle(AccessCommand request, CancellationToken cancellationToken)
        {
            var tokenHandler = new JwtSecurityTokenHandler();

            var claims = new List<Claim>()
            {
                new Claim(ClaimTypes.NameIdentifier, request.IdAccount.ToString()),
                new Claim(ClaimTypes.Role, request.Role)
            };

            var tokenDesc = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(claims),
                NotBefore = DateTime.Now,
                Issuer = _jwtSettings.Issuer,
                Expires = DateTime.Now.AddHours(_jwtSettings.Exp),
                SigningCredentials = new SigningCredentials(
                    new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwtSettings.Key)),
                    SecurityAlgorithms.HmacSha256Signature)
            };

            var token = tokenHandler.CreateToken(tokenDesc);
            var jwtToken = tokenHandler.WriteToken(token);
           
            return new BaseResponse<AccessResponse>()
            {
                Success = true,
                Data = new AccessResponse { Token = jwtToken }
            };
        }
    }
}

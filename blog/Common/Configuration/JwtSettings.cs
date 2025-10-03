using System.ComponentModel.DataAnnotations;

namespace blog.Common.Configuration
{
    public class JwtSettings
    {
        [Required(ErrorMessage = "JwtKey đang rỗng")]
        [MinLength(32, ErrorMessage = "JWT Key < 32)")]
        public string Key { get; set; } = null!;

        [Required(ErrorMessage = "JwtIssuer đang rỗng")]
        public string Issuer { get; set; } = null!;

        [Required(ErrorMessage = "JwtExp đang rỗng")]
        public int Exp { get; set; }
    }
}

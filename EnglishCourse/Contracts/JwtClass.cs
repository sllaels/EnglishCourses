using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using EnglishCourse.Interface;
namespace EnglishCourse.Contracts
{
    public class JwtClass:IJwt
    {
        private readonly IConfiguration _configuration;
        private UserManager<IdentityUser> _userManager;


        public  JwtClass(IConfiguration configuration, UserManager<IdentityUser> userManager)
        {
            _configuration = configuration;
            _userManager = userManager;
    
        }

        public  async Task<string> GenerateJwtToken(IdentityUser user)
        {
            var jwtSettings = _configuration.GetSection("Jwt");
            var signature = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings["Key"]));
            var claims = new List<Claim>
            {
              new Claim(ClaimTypes.NameIdentifier,user.Id),
              new Claim(ClaimTypes.Name, user.UserName),
              new Claim (ClaimTypes.Email, user.Email),
              new Claim(JwtRegisteredClaimNames.Sub,user.Id),
              new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
            };
            var roles = await _userManager.GetRolesAsync(user);
            foreach (var role in roles)
            {
                claims.Add(new Claim(ClaimTypes.Role, role));
            }
            var token = new JwtSecurityToken
                (
                issuer: jwtSettings["Issuer"],
                audience: jwtSettings["Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(60),
                signingCredentials: new SigningCredentials
                (
                    signature,
                    SecurityAlgorithms.HmacSha256
                )
                );
            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}

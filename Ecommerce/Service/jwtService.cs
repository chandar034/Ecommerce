using Ecommerce.DTOs.UserDTOs;
using Ecommerce.Model;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace Ecommerce.Service
{
    public class jwtService
    {
        private readonly IConfiguration _config;
        public jwtService(IConfiguration configuration)
        {
            _config = configuration;
        }
        public string GenerateToken(RegisterationRequestDTOs dto)
        {
            var claims = new List<Claim>()
            {
              
              new Claim(ClaimTypes.Email, dto.Email),
              new Claim(ClaimTypes.Role, "User")

            };
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Key"]!));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: _config["Jwt:Issuer"],
                audience: _config["Jwt: Audience"],
                claims: claims,
                expires: DateTime.Now.AddMinutes(60),
                signingCredentials: creds


                );



            
            return new JwtSecurityTokenHandler().WriteToken(token);
        }

    }
}

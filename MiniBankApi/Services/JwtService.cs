using Microsoft.IdentityModel.Tokens;
using MiniBankApi.Interfaces;
using MiniBankApi.Models;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace MiniBankApi.Services
{
    public class JwtService : IJwtService
    {
        public string GenerateToken( AppUser user, IConfiguration config)
        {
            var claims = new[]
            {
      new Claim(
        ClaimTypes.Name,
        user.Email),

      new Claim(
        ClaimTypes.Role,
        user.Role)
   };

            var key =
               new SymmetricSecurityKey(
                  Encoding.UTF8.GetBytes(
                    config["Jwt:Key"]));

            var creds =
               new SigningCredentials(
                  key,
                  SecurityAlgorithms.HmacSha256);

            var token =
               new JwtSecurityToken(
                  issuer: config["Jwt:Issuer"],
                  audience: config["Jwt:Audience"],
                  claims: claims,
                  expires:
                     DateTime.Now.AddHours(2),
                  signingCredentials: creds
               );

            return new JwtSecurityTokenHandler()
               .WriteToken(token);
        }
    }
}

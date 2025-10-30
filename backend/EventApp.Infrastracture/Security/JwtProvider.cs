using EventApp.Domain.Entity;
using EventApp.Domain.Interfaces;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace EventApp.Infrastracture.Security
{
    public class JwtProvider : IJwtProvider
    {
        private readonly JwtOptions _options;

        public JwtProvider(JwtOptions options)
        {
            _options = options;
        }

        public string Generate(User user)
        {
            var claims = new[]
            {
                new Claim(ClaimTypes.Sid, user.Id.ToString()),
                new Claim(ClaimTypes.Email, user.Email),
                new Claim(ClaimTypes.Name, user.Name)
            };

            var signingKey = new SigningCredentials(
                new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_options.SecretKey)),
                SecurityAlgorithms.HmacSha256
            );

            var jwtToken = new JwtSecurityToken(
                expires: DateTime.UtcNow.AddHours(_options.ExpiresHours),
                claims: claims,
                signingCredentials: signingKey
            );

            return new JwtSecurityTokenHandler().WriteToken(jwtToken);
        }
    }
}

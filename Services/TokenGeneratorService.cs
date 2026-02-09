using jwtApp.Models;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;

namespace jwtApp.Services
{
    public static class TokenGeneratorService
    {
        public static List<Claim> CreateClaims(UserJwt userFind)
        {
            var claims = new List<Claim>
            {
                new("Id", userFind.Id.ToString()),
                new("Name", userFind.Name),
                new("Email", userFind.Email),
                new("Resources", string.Join(",", userFind.Resources.Select(x=>x.Name))),
                new("Role", "Admin"),
             };
            return claims;
        }

        public static string GenerateToken(IConfiguration config, List<Claim> claims)
        {
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(config["Jwt:Key"]!));

            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: config["Jwt:Issuer"],
                audience: config["Jwt:Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(int.Parse(config["Jwt:ExpireMinutes"])),

                signingCredentials: creds
            );

            var tokenString = new JwtSecurityTokenHandler().WriteToken(token);
            return tokenString;

        }
    }
}

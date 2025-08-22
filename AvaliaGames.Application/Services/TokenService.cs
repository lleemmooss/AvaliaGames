using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using AvaliaGames.Domain.Enums;
using Microsoft.IdentityModel.Tokens;
using System.Configuration;

namespace AvaliaGames.Application.Services
{
    public static class TokenService
    {
        private static readonly string SecretKey = ConfigurationManager.AppSettings["JwtSecretKey"];
        private static readonly int ExpirationMinutes = 60;

        // NOVO: aceita Claims diretamente
        public static string GenerateToken(IEnumerable<Claim> claims)
        {
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(SecretKey));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: "AvaliaGames",
                audience: "AvaliaGamesClient",
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(ExpirationMinutes),
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        // Sobrecarga compatível com username + role (mantida para backward compatibility)
        public static string GenerateToken(string username, UserRole role, int userId)
        {
            var claims = new[]
            {
                new Claim("username", username),
                new Claim(ClaimTypes.Role, role.ToString()),
                new Claim("Id", userId.ToString()) // opcional, caso queira usar futuramente
            };

            return GenerateToken(claims);
        }

        public static ClaimsPrincipal ValidateToken(string token)
        {
            var tokenHandler = new JwtSecurityTokenHandler();
            var key = Encoding.UTF8.GetBytes(SecretKey);

            var validationParameters = new TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidateAudience = true,
                ValidateIssuerSigningKey = true,
                ValidIssuer = "AvaliaGames",
                ValidAudience = "AvaliaGamesClient",
                IssuerSigningKey = new SymmetricSecurityKey(key),
                ClockSkew = TimeSpan.Zero
            };

            SecurityToken validatedToken;
            var principal = tokenHandler.ValidateToken(token, validationParameters, out validatedToken);

            return principal;
        }
    }
}


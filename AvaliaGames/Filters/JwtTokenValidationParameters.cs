using Microsoft.IdentityModel.Tokens;
using System;
using System.Text;

namespace AvaliaGames.Web.Filters
{
    public static class JwtTokenValidationParameters
    {
        public static TokenValidationParameters Get()
        {
            return new TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidIssuer = "AvaliaGamesIssuer",

                ValidateAudience = true,
                ValidAudience = "AvaliaGamesAudience",

                ValidateIssuerSigningKey = true,
                IssuerSigningKey = new SymmetricSecurityKey(
                    Encoding.UTF8.GetBytes("sua_chave_super_secreta_aqui")
                ),

                ValidateLifetime = true,
                ClockSkew = TimeSpan.Zero
            };
        }
    }
}

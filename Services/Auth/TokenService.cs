using Microsoft.AspNetCore.Authentication.JwtBearer;
using System.Security.Claims;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using Microsoft.IdentityModel.JsonWebTokens;
using ECommerce.Model.Identity;
using System.Security.Cryptography;
using System.IdentityModel.Tokens.Jwt;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Concurrent;

namespace ECommerce.Services.Auth
{
    public class TokenService(IConfiguration configuration)
    {
        public string GeneratorToken(AccountModel user)
        {
            var claim = new[]
            {
                    new Claim(Microsoft.IdentityModel.JsonWebTokens.JwtRegisteredClaimNames.Sub, user.Id.ToString()),
                    new Claim(Microsoft.IdentityModel.JsonWebTokens.JwtRegisteredClaimNames.UniqueName, user.UserName)
            };

            return GerarToken(claim);
        }

        public string GenerateTokenResetPassword(string email)
        {
            var claim = new[] 
            {
                new Claim(Microsoft.IdentityModel.JsonWebTokens.JwtRegisteredClaimNames.Sub, email),
                new Claim("purpose", "reset_password"),
                new Claim(Microsoft.IdentityModel.JsonWebTokens.JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
            };
            return GerarToken(claim);
        }
        public string GeneratorTokenClaim(IEnumerable<Claim> claim)
        {
            return GerarToken(claim);
        }

        public string GerarToken(IEnumerable<Claim> claim)
        {
            var Key_Token = Environment.GetEnvironmentVariable("K_TOKEN");
            var Audience = configuration["Jwt:Audience"];
            var Issuer = configuration["Jwt:Issuer"];
            var Expires = configuration["Jwt:ExpireHours"];

            var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(Key_Token));
            var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha512);

            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(claim),
                Expires = DateTime.UtcNow.AddHours(Convert.ToInt32(Expires)),
                Issuer = Issuer,
                Audience = Audience,
                //Acima está o payload
                SigningCredentials = credentials
            };
            var tokenHandler = new JsonWebTokenHandler();
            string token = tokenHandler.CreateToken(tokenDescriptor);
            return token;
        }

        public string GenerateRefreshToken()
        {
            var randomNumber = new byte[64];
            using var rng = RandomNumberGenerator.Create();
            rng.GetBytes(randomNumber);
            return Convert.ToBase64String(randomNumber);
        }

        public ClaimsPrincipal GetPrincipal(string token)
        {
            var Key_Token = Environment.GetEnvironmentVariable("K_TOKEN");
            var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(Key_Token));

            var tokenValidation = new TokenValidationParameters
            {
                ValidAudience = configuration["Jwt:Audience"],
                ValidAlgorithms = new[] { SecurityAlgorithms.HmacSha512 },
                ValidIssuer = configuration["Jwt:Issuer"],
                ValidateAudience = true,
                ValidateIssuer = true,
                ValidateIssuerSigningKey = true,
                IssuerSigningKey = securityKey,
                ValidateLifetime = true
            };

            var tokenHandler = new JwtSecurityTokenHandler();
            var principal = tokenHandler.ValidateToken(token, tokenValidation, out var securityToken);
            if (securityToken is not JwtSecurityToken jwtSecurityToken || !jwtSecurityToken.Header.Alg.Equals(SecurityAlgorithms.HmacSha512,
                StringComparison.InvariantCultureIgnoreCase))
                throw new Exception();

            return principal;
        }

        private static ConcurrentDictionary<string, string> _refreshToken = new();

        public static void AddRefresh(string username, string refreshToken)
            => _refreshToken[username] = refreshToken;

        public static string GetRefresh(string username)
            => _refreshToken.TryGetValue(username, out var refreshToken) ? refreshToken : null;

        public void DeleteRefresh (string username, string refreshToken)
            => _refreshToken.TryRemove(username, out _);
    }
}

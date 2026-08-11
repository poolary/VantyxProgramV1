using ECommerce.Services.Auth;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Infrastructure;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace ECommerce.Services.ResetPassword
{
    public class ConfirmCodeService(TokenService tokenService, CacheService cacheService, ILogger<ConfirmCodeService> logger)
    {
        public async Task<string> ConfirmCode(string email, string code)
        {
            if (string.IsNullOrEmpty(code) || string.IsNullOrEmpty(email))
                throw new ArgumentException("Code or email is null or empty.");

            var codeCacheKey = await cacheService.GetAsync($"emailCode:{email.ToLower().Trim().Normalize()}");

            if (code != codeCacheKey || string.IsNullOrEmpty(codeCacheKey))
                throw new Exception();
            
            var claims = new[]
            {
            new Claim(JwtRegisteredClaimNames.Sub, email),
            new Claim("purpose", "password_reset_step") // token NOVO, prova que passou pelo passo 2
            };

            await cacheService.DeleteByKeyAsync(codeCacheKey);

            var newToken = tokenService.GeneratorTokenClaim(claims);
            logger.LogInformation($"{newToken}");
            await cacheService.SetAsync
            (
                $"token_to_reset_password:{newToken}", // KEY
                email, //VALUE
                TimeSpan.FromMinutes(3) //EXPIRE
            );

            return newToken;
        }
    }
}

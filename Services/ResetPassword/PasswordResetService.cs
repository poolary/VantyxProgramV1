using ECommerce.Authentication;
using ECommerce.Data;
using ECommerce.Dto.Request;
using ECommerce.Model;
using ECommerce.Model.Identity;
using ECommerce.Services.Auth;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Services.ResetPassword;

public class PasswordResetService(TokenService tokenService, CacheService cacheService, AppDbContext context, IHashGenerator hash, ILogger<PasswordResetService> logger)
{
    public async Task<string> ResetPassword(string token, string newPassword)
    {
        try
        {
            if (token == null)
            throw new NullReferenceException();

            var principal = tokenService.GetPrincipal(token)
                ?? throw new Exception();

            string cacheKey = $"token_to_reset_password:{principal}";

            var email = await cacheService.GetAsync(cacheKey);

            if (email == null)
            {
                logger.LogError(cacheKey);
                logger.LogError(email);
                throw new NullReferenceException(email);
            }
            
            var user = await context.Users.FirstOrDefaultAsync(x => x.Email == email);

            Guid uid = Guid.NewGuid();

            var generatedHash = hash.HashPassword(newPassword, out byte[] salt, uid);
            user.PasswordHash = generatedHash;
            await context.SaveChangesAsync();
            await cacheService.DeleteByKeyAsync(cacheKey);

            return "Ok";
        }
        catch (Exception ex)
        {
            logger.LogError($"{ex.Message}, {ex.StackTrace}");
            return "Not ok";
        }
    }
}


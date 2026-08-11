using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;

namespace ECommerce.Services.Auth
{
    public class RefreshTokenService(ILogger<RefreshTokenService> logger, TokenService tokenService)
    {
        public IActionResult Refresh(string token, string refreshToken)
        {
            var principal = tokenService.GetPrincipal(token);

            var username = principal.Identity.Name;

            var savedRefreshToken = TokenService.GetRefresh(username);

            if (savedRefreshToken != refreshToken)
                throw new SecurityTokenException();

            var newToken = tokenService.GeneratorTokenClaim(principal.Claims);

            var newRefreshToken = tokenService.GenerateRefreshToken();

            tokenService.DeleteRefresh(username, savedRefreshToken);
            TokenService.AddRefresh(newToken, newRefreshToken);

            return new 
                ObjectResult
                (new
                {
                    Token = newToken,
                    RefreshToken = newRefreshToken
                }
            );
        }
    }
}

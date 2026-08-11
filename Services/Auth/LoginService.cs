using ECommerce.Authentication;
using ECommerce.Dto.Request;
using ECommerce.Dto.Response;
using ECommerce.Services.Auth;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.Services.User
{
    public class LoginService(ILogger<LoginService> logger, UserService userService, TokenService tokenService)
    {
        public async Task<IActionResult> Authenticate(LoginRequestDto dto)
        {
            if (dto == null)
                throw new NullReferenceException("Dto null");
            var userExist = await userService.GetByEmail(dto.Email);
            if (userExist == null)
                throw new NullReferenceException(nameof(dto));

            var passwordIsCorrect = Verify.VerifyPassword(dto.Password, userExist.PasswordHash);
            if (!passwordIsCorrect)
                throw new Exception("A senha está incorreta.");

            var token = tokenService.GeneratorToken(userExist);
            var refreshToken = tokenService.GenerateRefreshToken();

            TokenService.AddRefresh(userExist.UserName, refreshToken);

            var response = new LoginResponseDto
            {
                AccessToken = token,
                RefreshToken = refreshToken
            };
            logger.LogInformation("Login realizado com sucesso");

            return new OkResult();
        }
    }
}
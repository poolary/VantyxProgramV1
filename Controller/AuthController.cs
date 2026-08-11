using ECommerce.Authentication;
using ECommerce.Dto.Request;
using ECommerce.Model.Identity;
using ECommerce.Services;
using ECommerce.Services.Auth;
using ECommerce.Services.User;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using Microsoft.VisualStudio.TestPlatform.ObjectModel;

namespace ECommerce.Controller
{
    [Route("/api/v1/authentication/")]
    [ApiController]
    public class AuthController(UserService service, TokenService tokenService, ILogger<UserController> logger,
        LoginService loginService, RegisterService registerService, RefreshTokenService refreshTokenService
        ) : ControllerBase
    {
        [HttpPost("user_register")]
        [EndpointSummary("UserEntity Register")]
        [EndpointDescription("Aqui você pode registar um usuário padrão")]
        public async Task<IActionResult> Register([FromBody] RegisterUserRequestDto dto)
        {
            await registerService.Register(dto);
            return Ok(new { Message = $"Seu cadastro foi realizado com sucesso, boas vindas a nosso serviço, {dto.Nome}!!" });
        }

        [HttpPost("user_login")]
        [EndpointSummary("UserEntity Login")]
        [EndpointDescription("O login do usuário, autenticação com argon2")]
        public async Task<ActionResult<dynamic>> Authenticate([FromBody] LoginRequestDto dto)
        {
            await loginService.Authenticate(dto);
            return Ok(new { Message = "Login realizado com sucesso."});
        }

        [HttpPost("refresh_token")]
        public async Task<IActionResult> Refresh([FromBody] string token, string refreshToken)
        {
            refreshTokenService.Refresh(token, refreshToken);
            return Ok();
        }
    } 
}

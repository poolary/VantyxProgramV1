using Microsoft.AspNetCore.Authentication.JwtBearer;
using System.Security.Claims;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using DotNetEnv;
using ECommerce.Model;
using Pomelo.EntityFrameworkCore.MySql.Query.ExpressionVisitors.Internal;
using Microsoft.IdentityModel.JsonWebTokens;

namespace ECommerce.Authentication
{
    public class TokenGenerator(IConfiguration configuration)
    {
        private IConfiguration _configuration;
        private UserEntity _user;
        public string GeneratorToken(UserEntity user)
        {
            _configuration = configuration;
            _user = user;
            var Key_Token = Environment.GetEnvironmentVariable("K_TOKEN");
            var Audience = configuration["Jwt:Audience"];
            var Issuer = configuration["Jwt:Issuer"];
            var Expires = configuration["Jwt:ExpireHours"];

            var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(Key_Token));
            var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha512);

            var tokenDescriptor = new SecurityTokenDescriptor
            {
                //
                Subject = new ClaimsIdentity(new[]
                {
                    new Claim(JwtRegisteredClaimNames.Sub, _user.Uid.ToString()),
                    new Claim(JwtRegisteredClaimNames.UniqueName, _user.Nome),
                    new Claim(JwtRegisteredClaimNames.FamilyName,  _user.Sobrenome),
                    new Claim(JwtRegisteredClaimNames.Email, _user.Email)
                }),
                Expires = DateTime.UtcNow.AddHours(Convert.ToInt16(Expires)),
                Issuer = Issuer,
                Audience = Audience,
                //Acima está o payload
                SigningCredentials = credentials
            };
            var tokenHandler = new JsonWebTokenHandler();
            string token = tokenHandler.CreateToken(tokenDescriptor);
            return token;
        }
    }
}

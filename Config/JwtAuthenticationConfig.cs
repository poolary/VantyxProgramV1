using Microsoft.IdentityModel.Tokens;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using System.Text;
using DotNetEnv;

namespace ECommerce.Config
{
    public class JwtAuthenticationConfig(IConfiguration configuration)
    {
        private readonly static string JwtAuthPassword = Environment.GetEnvironmentVariable("K_TOKEN");
        private readonly IConfiguration _configuration = configuration;
        public void ConfigureService(IServiceCollection service, IConfiguration configuration)
        {
            service.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer( options =>
            {
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,
                    ValidIssuer = _configuration["Jwt:Issuer"],
                    ValidAudience = _configuration["Jwt:Audience"],   
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(JwtAuthPassword))
                };
            });
        }
    }
}

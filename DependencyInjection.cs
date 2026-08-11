using ECommerce.Authentication;
using ECommerce.Repository;
using ECommerce.Services;
using ECommerce.Services.Auth;
using ECommerce.Services.ResetPassword;
using ECommerce.Services.User;
using ECommerce.Validators;

namespace ECommerce
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddApplicationServices(this IServiceCollection services)
        {
            services.AddScoped<UserService>();
            services.AddScoped<LoginService>();
            services.AddScoped<RegisterService>();
            services.AddSingleton<CacheService>();
            services.AddTransient<TokenService>();
            services.AddScoped<ConfirmCodeService>();
            services.AddTransient<RefreshTokenService>();
            services.AddScoped<EmailCodeService>();
            services.AddScoped<PasswordResetService>();
            services.AddTransient<PaymentService>();
            services.AddScoped<DeveloperRegisterService>();

            services.AddTransient<IHashGenerator, HashGenerator>();

            services.AddTransient<CepValidator>();
            services.AddTransient<CpfValidtor>();
            services.AddTransient<CnpjValidator>();

            services.AddHttpClient<CepValidator>();

            services.AddTransient<UserRepository>();

            services.AddScoped<CookieCreator>();

            return services;
        }
    }
}

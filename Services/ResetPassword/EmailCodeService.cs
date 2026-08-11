using System.Net;
using System.Net.Mail;
using System.Security.Cryptography;
using System.Text.Json;
using Xunit;
using System.Runtime.CompilerServices;
using ECommerce.Dto.Request;
using ECommerce.Services.Auth;

namespace ECommerce.Services.ResetPassword;

public class EmailCodeService(CacheService cacheService, ILogger<EmailCodeService> logger, TokenService tokenService)
{
    public async Task<string> SendCodeToEmail(string email)
    {
        try
        {
            string cacheKey = $"emailCode:{email.ToLower().Trim().Normalize()}";

            var bytes = new byte[8];
            RandomNumberGenerator.Fill(bytes);

            string code = (BitConverter.ToUInt32(bytes, 0) % 90000000 + 10000000).ToString();

            var cache = await cacheService.GetAsync(cacheKey);
            if (cache != null)
                throw new NullReferenceException();

            await cacheService.SetAsync
                (
                    cacheKey, // KEY
                    code, //VALUE
                    TimeSpan.FromMinutes(3) //EXPIRE
                );

            var smtpHost = Environment.GetEnvironmentVariable("MAIL_HOST");
            var smtpPort = int.Parse(Environment.GetEnvironmentVariable("MAIL_PORT")!);
            var smtpUser = Environment.GetEnvironmentVariable("MAIL_USERNAME");
            var smtpPassword = Environment.GetEnvironmentVariable("MAIL_PASSWORD");
            var fromEmail = Environment.GetEnvironmentVariable("MAIL_FROM_EMAIL");
            var fromName = Environment.GetEnvironmentVariable("MAIL_FROM_NAME");
            var enableSsl = bool.Parse(Environment.GetEnvironmentVariable("MAIL_ENABLE_SSL")!);

            logger.LogInformation("Dados do smtp lidos com sucesso");

            var smtp = new SmtpClient(smtpHost, smtpPort)
            {
                EnableSsl = enableSsl,
                Credentials = new NetworkCredential(smtpUser, smtpPassword)
            };

            var mail = new MailMessage
            {
                From = new MailAddress(fromEmail!, fromName),
                Subject = "Verification Code to Recover your Email",
                IsBodyHtml = true,
                Body = $"Seu código de recuperação é: {code}. Esse código expirará em 3 minutos."
            };
            
            mail.To.Add(email);
            await smtp.SendMailAsync(mail);
            logger.LogInformation("Código enviado ao email");

            return "Ok";
        }
        catch (Exception ex) 
        {
            throw new Exception(ex.Message);
        }
    }
}


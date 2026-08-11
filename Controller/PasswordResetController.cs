using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Design;
using System.Collections.Generic;
using System;
using Microsoft.EntityFrameworkCore;
using ECommerce.Dto.Request;
using ECommerce.Services.ResetPassword;

namespace ECommerce.Controller
{
    [ApiController]
    [Route("api/v1/password_reset/")]
    public class PasswordResetController(EmailCodeService emailCodeService, PasswordResetService resetService, ConfirmCodeService confirmCodeService) : ControllerBase
    {
        [HttpPost("send_code_to_email")]
        [EndpointDescription("Aqui você pode enviar um código para o email que for definido")]
        [EndpointSummary("Send code to email")]
        public async Task<IActionResult> SendCodeAsync([FromBody] string email)
        {
            var codeSend = await emailCodeService.SendCodeToEmail(email);
            return codeSend == "Ok" ? Ok() : BadRequest("Failed to send code");
        }
        [HttpPost("confirmação_de_código")]
        [EndpointDescription("Aqui você confirma o código que foi enviado para o email para conseguir o token para trocar de senha")]
        [EndpointSummary("Confirm your code to change your password")]
        public async Task<IActionResult> InserirCodigoAsync(string email ,string code)
        {
            var confirmation = await confirmCodeService.ConfirmCode(email, code);
            if(confirmation == null) {
                return BadRequest("Failed to confirm code");
            }
            return Ok();
        }
        [HttpPost("reset_password")]
        [EndpointDescription("Aqui você pode resetar sua senha após confirmar o código")]
        [EndpointSummary("Reset your password")]
        public async Task<IActionResult> ResetPasswordAsync(string token, string newpassword)
        {
            var reset = await resetService.ResetPassword(token, newpassword);
            return reset == "Ok" ? Ok() : BadRequest(reset);
        }
    }
}

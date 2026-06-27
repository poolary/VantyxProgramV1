using ECommerce.Authentication;
using ECommerce.Database;
using ECommerce.Dto;
using ECommerce.Model;
using ECommerce.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Design;
using Pomelo.EntityFrameworkCore.MySql;
using System;
using System.Collections.Generic;
using System.Text;

namespace ECommerce.Controller
{
    [ApiController]
    [Route("api/v1/user")]
    public class UserController(UserService service, TokenGenerator tokenGenerator) : ControllerBase
    {
        private readonly UserService _service = service;
        private TokenGenerator _tokenGenerator = tokenGenerator;

        [HttpPost]
        public async Task<IActionResult> RegisterUsuárioNovo([FromBody]UserDto dto) 
        {
            var result = await _service.RegisterYourAccount(dto);
            var tk = _tokenGenerator.GeneratorToken(result);

            return Ok(new { User = result, Token = tk});
        }
    }
}

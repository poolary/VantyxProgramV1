using ECommerce.Authentication;
using ECommerce.Data;
using ECommerce.Dto;
using ECommerce.Model;
using ECommerce.Model.Identity;
using ECommerce.Repository;
using ECommerce.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Pomelo.EntityFrameworkCore.MySql;
using System;
using System.Collections.Generic;
using System.Text;

namespace ECommerce.Controller;

[ApiController]
[Route("api/v1/user/")]
public class UserController(UserRepository userRepository) : ControllerBase    //SERÁ USADO SOMENTE PARA CRUD
{
    //GET/Me        <= SUAS INFORMAÇÕES ( EU )
    //Get/{Id}      <= pessoa especifica
    //Get           <= retorna geral
    [HttpGet]
    public async Task<ActionResult<dynamic>> GetAllAsync() => await userRepository.GetAllAsync();
    
}


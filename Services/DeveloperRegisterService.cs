using Castle.Components.DictionaryAdapter.Xml;
using ECommerce.Data;
using ECommerce.Dto.Request;
using ECommerce.Enums;
using ECommerce.Model;
using ECommerce.Model.Developer;
using ECommerce.Model.Identity;
using ECommerce.Services.Auth;
using ECommerce.Validators;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NSubstitute.Core.Arguments;
using StackExchange.Redis;
using Superpower.Parsers;
using System.Security.Principal;

namespace ECommerce.Services
{
    public class DeveloperRegisterService(ILogger<DeveloperRegisterService> logger, AppDbContext context, CacheService cacheService, 
        CpfValidtor cpfValid, CnpjValidator cnpjValid, CepValidator cepValid, UserManager<AccountModel> userManager, RoleManager<IdentityRole<Guid>> roleManager)
    {
        public async Task<IActionResult> CreateDeveloperAsync(DeveloperEntityRequestDto dto)
        {
            if (dto == null) throw new ArgumentNullException(nameof(dto));

            var userExist = await context.Users.FirstOrDefaultAsync(u => u.Email == dto.Email);
            if (userExist == null)
            {
                logger.LogError($"Cadastro inválido. Email não cadastrado");
                throw new Exception();
            }

            var devExists = await context.DeveloperEntity.AnyAsync(
            x => x.Cpf == dto.Cpf ||
            x.DeveloperName == dto.DeveloperName ||
            x.Cnpj == dto.Cnpj && x.Cnpj != null);
            if (devExists)
            {
                logger.LogError($"Cadastro inválido. {dto.GetComponentType().ToString()} já cadastrado.");
                throw new Exception();
            }

            if (!cpfValid.IsAValidCpf(dto.Cpf))
            {
                logger.LogError($"CPF inválido");

                if (dto.Cnpj != "00000000000000000000000000000000")
                    if (!cnpjValid.IsAValidCnpj(dto.Cnpj))
                        throw new Exception();
                    else
                        logger.LogInformation("Cpf e cnpj okays");

                throw new Exception();
            }
            if(dto.Cep != "00000000")
                if(!await cepValid.IsAValidCep(dto.Cep))
                    throw new Exception();

            var developer = new DeveloperEntityModel { 
                UserId = userExist.Id,
                Email = userExist.Email,
                DeveloperName = dto.DeveloperName,
                Cpf = dto.Cpf,
                Cnpj = dto.Cnpj,
                Description = dto.Description,
                GitHubUrl = dto.GitHubUrl,
                LinkedinUrl = dto.LinkedinUrl,
                Category = dto.Category,
                TechStack = dto.TechStack,
                DevelopmentTools = dto.DevelopmentTools,
                Seniority = dto.Seniority,
                Languages = dto.Languages,
                Cep = dto.Cep
            };

            var roleName = "Developer";

            var roleExists = await roleManager.RoleExistsAsync(roleName);
            if (!roleExists)
            {
                await roleManager.CreateAsync(new IdentityRole<Guid> { Name = roleName });
                logger.LogInformation("Role criada com sucesso");
            }

            var currentRoles = await userManager.GetRolesAsync(userExist);
            if (currentRoles.Any())
            {
                var removeResult = await userManager.RemoveFromRoleAsync(userExist, currentRoles.First());
                if (!removeResult.Succeeded)
                {
                    logger.LogError("Erro ao remover role do usuário");
                    throw new Exception("Erro ao remover role do usuário");
                }
            }
            var addResult = await userManager.AddToRoleAsync(userExist, roleName);
            if(!addResult.Succeeded)
            {
                logger.LogError("Erro ao adicionar role ao usuário");
                throw new Exception("Erro ao adicionar role ao usuário");
            }

            var user = await context.UserEntity.FirstOrDefaultAsync(x => x.Id == userExist.Id);
            if(user == null)
            {
                logger.LogError("Usuário não encontrado");
                throw new Exception("Usuário não encontrado");
            }

            user.Role = roleName;

            await context.AddAsync(developer);
            context.Update(user);
            await context.SaveChangesAsync();

            return new OkObjectResult(developer);
        }
    }
}
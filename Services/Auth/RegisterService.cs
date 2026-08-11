using ECommerce.Authentication;
using ECommerce.Data;
using ECommerce.Dto.Request;
using ECommerce.Enums;
using ECommerce.Model.Identity;
using ECommerce.Services.Auth;
using ECommerce.Validators;
using ECommerce.Validators.Rules;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Superpower.Model;

namespace ECommerce.Services.User
{
    public class RegisterService(
        UserService service,
        TokenService tokenService,
        ILogger<RegisterService> logger,
        AppDbContext context,
        RegisterUserDtoValidatorRules validate,
        IHashGenerator hash,
        CepValidator cepValid,
        UserManager<AccountModel> userManager,
        RoleManager<IdentityRole<Guid>> roleManager
        )
    {
        public async Task<IActionResult> Register(
            RegisterUserRequestDto dto,
            CancellationToken cancellationToken = default)
        {
            try
            {
                logger.LogInformation("Register acessado");

                if (dto == null)
                {
                    logger.LogError("Erro, informações de registro enviadas são nulas");
                    throw new NullReferenceException();
                }

                var emailExists = await context.Users.AnyAsync(x => x.Email == dto.Email);
                if (emailExists)
                {
                    logger.LogError("Este email já está cadastrado");
                    throw new ArgumentException("Email inválido. Insira um email único!");
                }

                var validacao = await validate.ValidateAsync(dto);
                if (!validacao.IsValid)
                {
                    logger.LogError("Erro de validação");
                    throw new FluentValidation.ValidationException(validacao.Errors);
                }

                logger.LogInformation("Validado com sucesso");

                Guid uid = Guid.NewGuid();
                var generatedHash = hash.HashPassword(dto.Password, out byte[] salt, uid);

                var account = new AccountModel()
                {
                    Id = Guid.NewGuid(),
                    UserName = dto.UserName,
                    NormalizedUserName = dto.UserName.Normalize().ToUpper().Trim(),
                    Email = dto.Email,
                    NormalizedEmail = dto.Email.Normalize().ToUpper().Trim(),
                    PasswordHash = generatedHash,
                    CreatedAt = DateTime.UtcNow,
                    SecurityStamp = Guid.NewGuid().ToString(),
                    ConcurrencyStamp = Guid.NewGuid().ToString()
                };
                account.UserId = account.Id;
                var userStatus = new UserAccountStatusModel()
                {
                    UserId = account.Id,
                    UserStatus = UserStatus.Ativo
                };

                var roleName = "Cliente";

                var result = await userManager.CreateAsync(account);
                if(!result.Succeeded)
                {
                    logger.LogError("Erro ao criar usuário");
                    throw new Exception($"Erro ao criar usuário: {string.Join(", ", result.Errors.Select(e => e.Description))}");
                }

                var roleExists = await roleManager.RoleExistsAsync(roleName);
                if (!roleExists)
                {
                    await roleManager.CreateAsync(new IdentityRole<Guid> { Name = roleName });
                    logger.LogInformation("Role criada com sucesso");
                }

                var roleResult = await userManager.AddToRoleAsync(account, roleName);
                if (!roleResult.Succeeded)
                {
                    logger.LogError("Erro ao atribuir role ao usuário");
                    throw new Exception("Erro ao atribuir role ao usuário");
                }

                var user = new UserEntityModel()
                {
                    Id = account.Id,
                    FirstName = dto.Nome,
                    LastName = dto.Sobrenome,
                    Gender = dto.Genero,
                    BirthDate = dto.DataDeAniversario,
                    Age = dto.Idade,
                    CreatedAt = DateTime.UtcNow,
                    UserAccountStatus = userStatus,
                    Role = roleName
                };


                logger.LogInformation("Dados gerados com sucesso");

                await context.UserEntity.AddAsync(user, cancellationToken);
                await context.SaveChangesAsync(cancellationToken);
                await context.UserStatus.AddAsync(userStatus, cancellationToken);
                await context.SaveChangesAsync(cancellationToken);

                var tk = tokenService.GeneratorToken(account);

                if (tk == null)
                {
                    logger.LogError("Token está nullable");
                    throw new ArgumentNullException();
                }

                return new OkObjectResult("Registro realizado com sucesso! " + tk);
            }
            catch (Exception ex)
            {
                logger.LogError($"Register_Error:{ex.Message}", "\n",ex);
                throw;
            }
        }
    }
}
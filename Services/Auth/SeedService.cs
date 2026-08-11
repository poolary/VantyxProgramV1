using ECommerce.Authentication;
using ECommerce.Data;
using ECommerce.Enums;
using ECommerce.Model.Communication;
using ECommerce.Model.Developer;
using ECommerce.Model.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System.Runtime.CompilerServices;
using Xunit;
using static System.Net.WebRequestMethods;

namespace ECommerce.Services.Auth;

public class SeedService
{
    public static async Task seedDatabase(IServiceProvider serviceProvider, CancellationToken cancellationToken = default) 
    {
        using var scope = serviceProvider.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole<Guid>>>();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<AccountModel>>();
        var logger = scope.ServiceProvider.GetRequiredService<ILogger<SeedService>>();
        var hash = scope.ServiceProvider.GetRequiredService<IHashGenerator>();

        try
        {
            logger.LogInformation("Database ta suave");
                await context.Database.MigrateAsync();

            logger.LogInformation("Sending Roles");
                await AddRoleAsync(roleManager, "Admin");
                await AddRoleAsync(roleManager, "Manager");
                await AddRoleAsync(roleManager, "Developer");
                await AddRoleAsync(roleManager, "Suporte");
                await AddRoleAsync(roleManager, "Empresa Verificada");
                await AddRoleAsync(roleManager, "Empresa");
                await AddRoleAsync(roleManager, "Freelancer Verificado");
                await AddRoleAsync(roleManager, "Freelancer");
                await AddRoleAsync(roleManager, "UserEntity");

            logger.LogInformation("Seending infos adm");

                var Email = Environment.GetEnvironmentVariable("DEV_EMAIL"); 
                var admUserName = "yPoolary_Dev";

            var uid = Guid.NewGuid();
            var Password = hash.HashPassword(Environment.GetEnvironmentVariable("DEV_PASSWORD"), out byte[] salt, uid);

            var emailExist = await userManager.FindByEmailAsync(Email);
            if (emailExist == null)
            {
                var adminAccount = new AccountModel
                {
                    Id = uid,
                    UserName = admUserName,
                    NormalizedUserName = admUserName.ToUpper().Trim().Normalize(),
                    Email = Email,
                    NormalizedEmail = Email.ToUpper().Trim().Normalize(),
                    PasswordHash = Password,
                    SecurityStamp = Guid.NewGuid().ToString(),
                    TwoFactorEnabled = false
                };
                var adminStatus = new UserAccountStatusModel
                {
                    UserStatus = UserStatus.Ativo,
                    OfflineTime = null,
                    UserId = uid
                };
                var adminUser = new UserEntityModel
                {
                    Id = uid,
                    Cpf = "0000000000",
                    FirstName = "Desenvolvedor",
                    LastName = "System",
                    BirthDate = new DateOnly (2007, 08, 10),
                    CreatedAt = DateTime.Now,
                    Gender = Gender.Homem,
                    UserAccountStatus = adminStatus,
                };
                var admDeveloper = new DeveloperEntityModel
                {
                    UserId = uid,
                    DeveloperName = admUserName,
                    Category = DeveloperType.BackEnd,
                    Email = Email,
                    GitHubUrl = "",
                    Cpf = adminUser.Cpf,
                    Description = "Desenvolvedor do sistema",
                    Languages = new List<LanguageModel>
                    {
                        new LanguageModel
                        {
                            Name = "Português",
                            Level = LanguagesLevel.Native
                        },
                        new LanguageModel
                        {
                            Name = "Inglês",
                            Level = LanguagesLevel.B2
                        }
                    },
                    DevelopmentTools = new List<string>
                    {
                        "Visual Studio 2026",
                        "Docker",
                        "Insomnia",
                        "Terminal"
                    },
                    TechStack = new List<TechStackModel>
                    {
                        new TechStackModel
                        {
                            TechnologyStack = "C#",
                            FirstTimeUsing = DateTime.Now,
                            HasProjects = true,
                            ProjectCount = 3,
                            SkillLevel = SkillLevel.Intermediario,
                            UrlProject = null
                        },
                        new TechStackModel
                        {
                            TechnologyStack = "MySql",
                            FirstTimeUsing = DateTime.Now,
                            HasProjects = true,
                            ProjectCount = 3,
                            SkillLevel = SkillLevel.Intermediario,
                            UrlProject = null
                        },
                        new TechStackModel
                        {
                            TechnologyStack = "ASP.NET CORE",
                            FirstTimeUsing = DateTime.Now,
                            HasProjects = true,
                            ProjectCount = 3,
                            SkillLevel = SkillLevel.Intermediario,
                            UrlProject = "https://github.com/poolary/WeaveProgramV1"
                        }
                    },
                    Seniority = Seniority.Junior
                };

                var result = await userManager.CreateAsync(adminAccount);

                if (result.Succeeded)
                {
                    logger.LogInformation("Infos do adm enviadas com sucesso.");
                    adminUser.Role = "Admin";
                    await context.AddAsync<UserEntityModel>(adminUser, cancellationToken);
                    await context.AddAsync<UserAccountStatusModel>(adminStatus, cancellationToken);
                    await context.AddAsync<DeveloperEntityModel>(admDeveloper, cancellationToken);
                    await context.SaveChangesAsync(cancellationToken);
                    await userManager.AddToRoleAsync(adminAccount, "Admin");
                }
                else 
                    logger.LogError($"Falha em criar a adm account.{string.Join(", ", result.Errors.Select(e => e.Description))}");
            }
        }
        catch (Exception ex)
        {
            logger.LogError(ex, " Error");
        }
    }

    private async static Task AddRoleAsync(RoleManager<IdentityRole<Guid>> roleManager, string roleName) 
    {
        if (!await roleManager.RoleExistsAsync(roleName))
        {
            var createRole = await roleManager.CreateAsync(new IdentityRole<Guid>(roleName));

            if (!createRole.Succeeded) 
                throw new Exception("Falha na criação da role");
        }
    }
}
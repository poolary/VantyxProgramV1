using ECommerce.Model;
using Microsoft.AspNetCore.Identity;

namespace ECommerce.Services
{
    public class SeedService
    {
        public static async Task seedDatabase(IServiceProvider serviceProvider) 
        {
            using var scope = serviceProvider.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<db>();
            var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
            var userManager = scope.ServiceProvider.GetRequiredService<UserManager<UserEntity>>();
            var logger = scope.ServiceProvider.GetRequiredService<ILogger<SeedService>>();

            try
            {
                logger.LogInformation("Database ta suave");
                await context.Db.EnsureCreateAsync();

                logger.LogInformation("Sending Roles");
                await AddRoleAsync(roleManager, "Admin");
                await AddRoleAsync(roleManager, "Manager");
                await AddRoleAsync(roleManager, "Developer");
                await AddRoleAsync(roleManager, "Suporte");
                await AddRoleAsync(roleManager, "Empresa Verificada");
                await AddRoleAsync(roleManager, "Empresa");
                await AddRoleAsync(roleManager, "Freelancer Verificado");
                await AddRoleAsync(roleManager, "Freelancer");
                await AddRoleAsync(userManager, "User");

                logger.LogInformation("Seending infos adm");
                var admEmail = "";
                if (userManager.FindByEmailAsync(admEmail) == null)
                {
                    var adminUser = new UserEntity
                    {
                        Nome = "",
                        Sobrenome = "",
                        Email = "",
                        PasswordHash = "",
                        Uid = Guid.NewGuid()
                    };
                }
            }
            catch (Exception ex)
            {
            }
        }
    }
}

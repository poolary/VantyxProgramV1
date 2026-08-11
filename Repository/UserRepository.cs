using ECommerce.Authentication;
using ECommerce.Data;
using ECommerce.Dto.Request;
using ECommerce.Enums;
using ECommerce.Model.Identity;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Repository
{
    public class UserRepository
    (
        IValidator<RegisterUserRequestDto> validate,
        IHashGenerator hash,
        ILogger<UserRepository> logger,
        AppDbContext context
    )
    {
        
        public async Task<List<UserEntityModel>> GetAllAsync(
            int skip = 0,
            int take = 25,
            CancellationToken cancellationToken = default
            )
        {
            try
            {
                logger.LogInformation("Pegando usuários");
                return await context.UserEntity
                    .AsNoTracking()
                    .Skip(skip)
                    .Take(take)
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                logger.LogError($"All_Users_Search_Error:{ex.Message}");
                return new List<UserEntityModel>();
            }
        }
        public async Task<UserEntityModel> GetByBirthdayAsync(
            int skip = 0,
            int take = 25,
            CancellationToken cancellationToken = default)
        {
            try
            {
                logger.LogInformation("Buscando usuários que fazem o aniversário hoje");
                var aniversario = DateOnly.FromDateTime(DateTime.Now);
                return await context.UserEntity
                    .AsNoTracking()
                    .Skip(skip)
                    .Take(take)
                    .FirstAsync(x => x.BirthDate == aniversario, cancellationToken);
            }
            catch (Exception ex)
            {
                logger.LogError($"Birthday_Search_Error:{ex.Message}");
                return new UserEntityModel();
            }
        }

        public async Task<UserEntityModel> GeByIdAsync(
            Guid id,
            int skip = 0,
            int take = 25,
            CancellationToken cancellationToken = default)
        {
            try
            {
                logger.LogInformation($"Buscando id");
                return await context.UserEntity
                    .AsNoTracking()
                    .Skip(skip)
                    .Take(take)
                    .FirstAsync(x => x.Id == id, cancellationToken);
            }
            catch (Exception ex)
            {
                logger.LogError($"Id_Search_Error:{ex.Message}");
                return new UserEntityModel();
            }
        }

        public async Task<AccountModel> GetByUserNameAsync(
            string userName,
            int skip = 0,
            int take = 25,
            CancellationToken cancellationToken = default)
        {
            try
            {
                logger.LogInformation("Buscando unicamente um username");
                return await context.Users
                    .AsNoTracking()
                    .Skip(skip)
                    .Take(take)
                    .FirstAsync(x => x.UserName == userName, cancellationToken);
            }
            catch (Exception ex)
            {
                logger.LogError($"UserName_Search_Error:{ex.Message}");
                return new AccountModel();
            }
        }
        public async Task<List<UserAccountStatusModel>> GetByStatusAsync(
            UserStatus status,
            int skip = 0,
            int take = 25,
            CancellationToken cancellationToken = default)
        {
            try
            {
                logger.LogInformation($"Buscando usuários onde status é: ({status})");
                return await context.UserStatus
                    .AsNoTracking()
                    .Skip(skip)
                    .Take(take)
                    .Where(x => x.UserStatus == status).ToListAsync();
            }
            catch (Exception ex)
            {
                logger.LogError($"Status_Search_Error:{ex.Message}");
                return new List<UserAccountStatusModel>();
            }
        }
        public async Task<AccountModel> GetByEmail(
            string email,
            int skip = 0,
            int take = 25,
            CancellationToken cancellationToken = default)
        {
            try
            {
                logger.LogInformation("Buscando unicamente um Email");
                return await context.Users
                    .AsNoTracking() 
                    .Skip(skip) 
                    .Take(take)
                    .FirstAsync(x => x.Email == email, cancellationToken);
            }
            catch (Exception ex)
            {
                logger.LogError($"Email_Search_Error:{ex.Message}");
                return new AccountModel();
            }

        }
    }
}
using ECommerce.Authentication;
using ECommerce.Dto;
using ECommerce.Model.Identity;
using FluentValidation;
using System.ComponentModel.DataAnnotations;
using ECommerce.Enums;
using ECommerce.Data;
using Microsoft.EntityFrameworkCore;
using ECommerce.Repository;
using System.Runtime.CompilerServices;

namespace ECommerce.Services;

public class UserService(UserRepository repository)
{

    public async Task<List<UserEntityModel>> GetAllAsync() 
        => await repository.GetAllAsync();
    public async Task<UserEntityModel> GetByIdAsync(Guid Id) 
        => await repository.GeByIdAsync(Id);
    public async Task<AccountModel> GetByUserName(String UserName)
        => await repository.GetByUserNameAsync(UserName);
    public async Task<UserEntityModel> GetByBirth(DateOnly BirthDate)
        => await repository.GetByBirthdayAsync();
    public async Task<AccountModel> GetByEmail(string Email)
        => await repository.GetByEmail(Email);
}


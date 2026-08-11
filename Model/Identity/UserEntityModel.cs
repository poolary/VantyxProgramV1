using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;
using ECommerce.Enums;

namespace ECommerce.Model.Identity;

public class UserEntityModel 
{
    public Guid Id { get; set; }
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public string? Cpf { get; set; }

    public Gender Gender { get; set; }

    public DateOnly BirthDate { get; init; }
    public byte Age { get; set; }

    public DateTimeOffset CreatedAt { get; init; } = DateTimeOffset.UtcNow.ToLocalTime();
    public string Role { get; set; }
    public UserAccountStatusModel UserAccountStatus { get; set; }
}


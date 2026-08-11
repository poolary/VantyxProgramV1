using ECommerce.Authentication;
using ECommerce.Model.Identity;
using FluentValidation;
using System.ComponentModel.DataAnnotations;
using ECommerce.Enums;
using ECommerce.Data;
using Microsoft.EntityFrameworkCore;
using ECommerce.Repository;
using System.Runtime.CompilerServices;
using Xunit;
using NSubstitute;
using Moq;
using ECommerce.Validators;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.AspNetCore.Identity.Data;
using ECommerce.Services;
using MySqlConnector;
using StackExchange.Redis;
using Microsoft.AspNetCore.Connections;
using ECommerce.Dto.Request;

namespace ECommerce.Tests.Services;

public class UserServiceTest
{
    private readonly Mock<IValidator<RegisterUserRequestDto>> _mockValidator;
    private readonly Mock<IHashGenerator> _mockHash;
    private readonly Mock<ILogger<UserRepository>> _mockLogger;
    private readonly AppDbContext _context;
    private readonly MySqlConnection MySql;

    public UserServiceTest() 
    {
        _mockValidator = new Mock<IValidator<RegisterUserRequestDto>>();
        _mockHash = new Mock<IHashGenerator>();
        _mockLogger = new Mock<ILogger<UserRepository>>();

        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        _context = new AppDbContext(options);
    }

    [Fact]
    public async Task RegisterAsync_ShouldReturnUserCreated()
    {
        var testUser = new RegisterUserRequestDto()
        {
            UserName = "Poolary",
            Nome = "Eduardo",
            Sobrenome = "Vieira",
            Email = "email@gmail.com",
            Password = "IUseToBeFree69**!!",
            DataDeAniversario = new DateOnly(2007, 08, 10),
            ConfirmPassword = "IUseToBeFree69**!!"
        };


        _mockValidator
        .Setup(x => x.ValidateAsync(
        It.IsAny<RegisterUserRequestDto>(),
        It.IsAny<CancellationToken>()))
        .ReturnsAsync(new FluentValidation.Results.ValidationResult());

        byte[] outSalt;
        _mockHash
            .Setup(h => h.HashPassword(testUser.Password, out outSalt, It.IsAny<Guid>()))
            .Returns(testUser.Password);
        var verify = Verify.VerifyPassword("IUseToBeFree69**!!", testUser.Password);

        var repo = new UserRepository
            (
            _mockValidator.Object,
            _mockHash.Object,
            _mockLogger.Object,
            _context
            );

    }
}
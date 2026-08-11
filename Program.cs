using ECommerce;
using ECommerce.Authentication;
using ECommerce.Data;
using ECommerce.Dto;
using ECommerce.Middleware;
using ECommerce.Model.Identity;
using ECommerce.Repository;
using ECommerce.Services;
using ECommerce.Services.Auth;
using ECommerce.Services.ResetPassword;
using ECommerce.Services.User;
using ECommerce.Validators;
using FluentValidation;
using FluentValidation.AspNetCore;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using StackExchange.Redis;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json.Serialization;

WebApplicationBuilder builder = WebApplication.CreateBuilder();

builder.Services.AddSwaggerGen();

builder.Services.AddMvc();
builder.Services.AddLogging();

DotNetEnv.Env.Load("./Environments/.env");


    var RHost = Environment.GetEnvironmentVariable("REDIS_HOST");
    var RPort = Environment.GetEnvironmentVariable("REDIS_PORT");
    var RPass = Environment.GetEnvironmentVariable("REDIS_PASSWORD");

    var connectionString = Environment.GetEnvironmentVariable("CONNECTIONSTRING_DEFAULTCONNECTION");
    var serverVersion = new MySqlServerVersion(new Version(5, 7, 44));

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseMySql(connectionString, serverVersion));

builder.Services.AddApplicationServices();

builder.Services.AddIdentity<AccountModel, IdentityRole<Guid>>(options =>
{
    options.Password.RequireNonAlphanumeric = true;
    options.Password.RequireDigit = true;
    options.Password.RequireLowercase = true;
    options.Password.RequiredLength = 10;
    options.Password.RequireUppercase = true;
    options.User.RequireUniqueEmail = true;
    options.SignIn.RequireConfirmedPhoneNumber = false; 
    options.SignIn.RequireConfirmedAccount = false;
    options.SignIn.RequireConfirmedEmail = false;
})
    .AddRoles<IdentityRole<Guid>>().AddEntityFrameworkStores<AppDbContext>().AddDefaultTokenProviders();

builder.Services.AddControllers().AddJsonOptions(options => options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));

builder.Services.AddFluentValidationAutoValidation();
builder.Services.AddFluentValidationClientsideAdapters();
builder.Services.AddValidatorsFromAssemblyContaining<Program>();

builder.Services.AddSingleton<IConnectionMultiplexer>(ConnectionMultiplexer.Connect($"{RHost}:{RPort}, password={RPass}"));

builder.Services.AddAuthentication("Bearer").AddJwtBearer(
    options => {
        options.Events = new Microsoft.AspNetCore.Authentication.JwtBearer.JwtBearerEvents
        {
            OnMessageReceived = context =>
            {
                context.Token = context.Request.Cookies["Access_Token"];
                return Task.CompletedTask;
            }
        };
    });
builder.Services.AddAuthorization();

builder.Services.AddCors(options =>
{
    options.AddPolicy("Allow all", policy =>
{
    policy.AllowAnyOrigin()
          .AllowCredentials()
          .AllowAnyMethod()
          .AllowAnyHeader();
});
});

WebApplication app = builder.Build();

if (app.Environment.IsDevelopment()) 
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

    await SeedService.seedDatabase(app.Services);

app.UseAuthentication();
app.UseAuthorization();

app.UseHttpsRedirection();

app.UseMiddleware<GlobalExceptionHandlingMiddleware>();

app.MapControllers();

app.Run();
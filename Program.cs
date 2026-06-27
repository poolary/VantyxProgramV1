using ECommerce.Authentication;
using ECommerce.Dto;
using ECommerce.Middleware;
using ECommerce.Services;
using FluentValidation;
using FluentValidation.AspNetCore;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using System.Text;
using System.Text.Json.Serialization;

WebApplicationBuilder builder = WebApplication.CreateBuilder();

builder.Services.AddSwaggerGen();

builder.Services.AddMvc();
builder.Services.AddLogging();

DotNetEnv.Env.Load("./Enviroments/.env");

Encoding.UTF8.GetBytes(Environment.GetEnvironmentVariable("KNOWN_SECRET"));

builder.Services.AddScoped<UserService>();
builder.Services.AddScoped<HashGenerator>();
builder.Services.AddScoped<TokenGenerator>();

builder.Services.AddIdentity<UserDto, IdentityRole>(options => {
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
    .AddEntityFrameworkStores<db>()
    .AddDefaultPreventTokens();

builder.Services.AddControllers().AddJsonOptions(options => options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));

builder.Services.AddFluentValidationAutoValidation();
builder.Services.AddFluentValidationClientsideAdapters();
builder.Services.AddValidatorsFromAssemblyContaining<Program>();

builder.Services.AddAuthorization();
builder.Services.AddAuthentication("Bearer").AddJwtBearer();

WebApplication app = builder.Build();

if (app.Environment.IsDevelopment()) 
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseAuthorization();
app.UseAuthentication();

app.UseHttpsRedirection();

app.UseMiddleware<GlobalExceptionHandlingMiddleware>();

app.MapControllers();

app.Run();
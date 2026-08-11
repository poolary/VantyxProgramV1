using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using ECommerce.Model.Identity;
using System.Text.Json;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using ECommerce.Model.Payment;
using ECommerce.Model.Product;
using ECommerce.Model.Developer;
using ECommerce.Model.Communication;
using ECommerce.Model.System;
using ECommerce.Model.Subscription;

namespace ECommerce.Data;

public class AppDbContext : IdentityDbContext<AccountModel, IdentityRole<Guid>, Guid>
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
    public DbSet<DeveloperEntityModel> DeveloperEntity { get; set; }
    public DbSet<EnterpriseModel> Enterprise { get; set; }
    public DbSet<DeveloperOfferingModel> DevelopmentOffering { get; set; }
    public DbSet<NotificationModel> Notification { get; set; }
    public DbSet<UserEntityModel> UserEntity { get; set; }
    public DbSet<UserMessageModel> Message { get; set; }
    public DbSet<UserAccountStatusModel> UserStatus {  get; set; }
    public DbSet<PaymentModel> Payment { get; set; }
    public DbSet<PaymentStatusHistoryModel> PaymentStatus { get; set; }
    public DbSet<ProposalModel> Proposal { get; set; }
    public DbSet<SubscriptionModel> Subscription { get; set; }
    public DbSet<SubscriptionPlanModel> SubscriptionPlan { get; set; }
    public DbSet<UserSubscriptionModel> UserSubscription { get; set; }


    //[WorkInProgress("Não use este método. Ele ainda não está totalmente implementado.")] public DbSet <CloudProduct> CloudProduct { get; set; }
    //[WorkInProgress("Não use este método. Ele ainda não está totalmente implementado.")] public DbSet <HostProduct> HostProduct { get; set; }

    /// <summary>
    /// COnfigurações do database
    /// </summary>
    /// <param name="modelBuilder
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        foreach (var entity in modelBuilder.Model.GetEntityTypes())
        {
            foreach (var property in entity.ClrType.GetProperties())
            {
                if (property.PropertyType == typeof(List<string>))
                {
                    var converter = new ValueConverter<List<string>, string>(
                             v => JsonSerializer.Serialize(v, (JsonSerializerOptions?)null),
                             v => JsonSerializer.Deserialize<List<string>>(v, (JsonSerializerOptions?)null) ?? new List<string>()
                         );

                    modelBuilder.Entity(entity.ClrType).Property(property.Name).HasConversion(converter);
                }

                if (property.PropertyType.IsEnum)
                {
                    modelBuilder.Entity(entity.ClrType).Property(property.Name).HasConversion<string>();
                }
            }
        }

        modelBuilder.Entity<PaymentModel>(options =>
        {
            options.Property(pay => pay.TotalAmount).HasPrecision(21, 2);
            options.Property(pay => pay.InstallmentAmount).HasPrecision(21, 2);
        });
        modelBuilder.Entity<DeveloperOfferingModel>(options =>
            {
                options.Property(devp => devp.MinimumAmount).HasPrecision(21, 2);
            });
        modelBuilder.Entity<EnterpriseModel>(options =>
        {
            options.Property(ent => ent.Rating).HasPrecision(2, 2);
        });
        modelBuilder.Entity<ProposalModel>(options =>
        {
            options.Property(prop => prop.FinalAmount).HasPrecision(21, 2);
        });

        //modelBuilder.Entity<SalaryDetail>(options =>
        //{
        //    options.Property(sald => sald.)
        //});
        foreach (var entity in modelBuilder.Model.GetEntityTypes()) 
        {
            foreach (var property in entity.GetProperties())
            {
                property.SetColumnName(ToSnakeCase(property.Name));
            }
        }
    }

    private static string ToSnakeCase(string input)
        => string.Concat(input.Select((c, i)
            => i > 0 && char.IsUpper(c) ? "_" + char.ToLower(c) : char.ToLower(c).ToString()));

}
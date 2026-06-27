using ECommerce.Model;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace ECommerce.Database
{
    public class ECommerce : DbContext
    {
        public ECommerce(DbContextOptions<ECommerce> options) : base(options) { }

        public DbSet <UserEntity> Users { get; set; }

        public DbSet <Product> Product{ get; set; }

        public DbSet <CloudProduct> CloudProduct { get; set; }           
        public DbSet <HostProduct> HostProducts { get; set; }
        public DbSet <ProgramingService> ProgramingService { get; set; }

        /// <summary>
        /// Transforma os JSONS dessas propriedades em strings
        /// </summary>
        /// <param name="modelBuilder"></param>
            protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<CloudProduct>().Property(x => x.Regiao).HasConversion<string>();
            modelBuilder.Entity<ProgramingService>().Property(x => x.Senioridade).HasConversion<string>();

            base.OnModelCreating(modelBuilder);
        }
    }
}

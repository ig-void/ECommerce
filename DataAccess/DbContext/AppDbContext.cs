using DataAccess.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Text;

namespace DataAccess
{
    public class AppDbContext : DbContext
    {
        public DbSet<User> Users { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<Order> Orders { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            
            if (!optionsBuilder.IsConfigured)
            {
                var config = new ConfigurationBuilder()
                    .SetBasePath(Directory.GetCurrentDirectory())
                    .AddJsonFile("appSetting.json", optional: false,reloadOnChange:true)
                    .Build();
                var connectionString = config.GetConnectionString("DefaultConnection");
                optionsBuilder.UseSqlServer(connectionString);
            }
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Order>()
                .HasOne(o => o.User)
                .WithMany(u => u.Orders)
                .HasForeignKey(o => o.UserId);

            modelBuilder.Entity<Order>()
                .HasOne(o => o.Product)
                .WithMany(u => u.Orders)
                .HasForeignKey(o => o.ProductId);

            modelBuilder.Entity<User>()
                .Property(o => o.Email)
                .IsRequired();

            modelBuilder.Entity<User>()
               .Property(o => o.Password)
               .IsRequired();

            modelBuilder.Entity<Product>()
                .Property(p => p.Name)
                .IsRequired();

            modelBuilder.Entity<User>()
                .HasData(new User { Id = 1, Email = "admin@gmail.com", Password = "admin123", IsAdmin = true });

            modelBuilder.Entity<Product>()
                .HasData(new Product {Id =1 , Name="Broom", Price=100 ,Stock=15, IsActive=true },
                         new Product { Id = 2, Name = "Mop", Price = 50, Stock = 20, IsActive = true },
                         new Product { Id = 3, Name = "Lunc Box", Price = 500, Stock =50, IsActive = true },
                         new Product { Id = 4, Name = "Bottle", Price = 200, Stock = 5, IsActive = true });
        }
    }
}

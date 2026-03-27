using System;
using Domain.Entiti;
using Infrastructure.Configurations;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Data;

public class DataContext(DbContextOptions<DataContext> options):DbContext(options)
{
    public DbSet<Product> Products{get;set;}
    public DbSet<Category> Categories{get;set;}
    public DbSet<Sale> Sales{get;set;}
    public DbSet<StockAdjustment> StockAdjustments{get;set;}
    public DbSet<Supplier> Suppliers{get;set;}
    protected override void OnModelCreating(ModelBuilder modelBuilder)
{
    // Entity Framework-ро огоҳ мекунем
    modelBuilder.ApplyConfiguration(new ProductConfiguration());
    modelBuilder.ApplyConfiguration(new CategoryConfiguration());
    modelBuilder.ApplyConfiguration(new SupplierConfiguration());
    modelBuilder.ApplyConfiguration(new SaleConfiguration());
    modelBuilder.ApplyConfiguration(new StockAdjustmentConfiguration());
}
}

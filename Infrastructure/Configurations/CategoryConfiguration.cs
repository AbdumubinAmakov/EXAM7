using System;
using Domain.Entiti;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Configurations;

public class CategoryConfiguration : IEntityTypeConfiguration<Category>
{
    public void Configure(EntityTypeBuilder<Category> builder)
    {
        builder.Property(c => c.Name)
        .IsRequired()
        .HasMaxLength(50);

        builder.HasMany(c=>c.Products)
        .WithOne(p=>p.Category)
        .HasForeignKey(p=>p.CategoryId);
    }
}

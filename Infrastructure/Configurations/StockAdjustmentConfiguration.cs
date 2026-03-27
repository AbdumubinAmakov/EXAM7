using System;
using Domain.Entiti;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Configurations;

public class StockAdjustmentConfiguration : IEntityTypeConfiguration<StockAdjustment>
{
    public void Configure(EntityTypeBuilder<StockAdjustment> builder)
    {
        builder.Property(sa => sa.Reason)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(sa => sa.AdjustmentDate)
            .IsRequired();

        // Алоқа бо Product (Many-to-One)
        builder.HasOne(sa => sa.Product)
            .WithMany(p => p.StockAdjustments)
            .HasForeignKey(sa => sa.ProductId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}

using Domain.Entiti;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

public class ProductConfiguration : IEntityTypeConfiguration<Product>
{
    public void Configure(EntityTypeBuilder<Product> builder)
    {
        // Ном ва дарозии майдон
        builder.Property(p => p.Name)
            .IsRequired()
            .HasMaxLength(100);

        // Нарх — 2 рақам пас аз вергул
        builder.Property(p => p.Price)
            .HasColumnType("decimal(18,2)");

        // Алоқа бо Category (Many-to-One)
        builder.HasOne(p => p.Category)
            .WithMany(c => c.Products)
            .HasForeignKey(p => p.CategoryId)
            .OnDelete(DeleteBehavior.Restrict);

        // Алоқа бо Supplier (Many-to-One)
        builder.HasOne(p => p.Supplier)
            .WithMany(s => s.Products)
            .HasForeignKey(p => p.SupplierId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
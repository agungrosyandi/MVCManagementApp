using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CoreBusiness.Model;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Plugin.Datastore.SQL.Database.Configuration;

public class ProductConfiguration : IEntityTypeConfiguration<Product>
{
    public void Configure(EntityTypeBuilder<Product> builder)
    {
        builder.HasKey(p => p.ProductId);

        builder.Property(p => p.Name).IsRequired().HasMaxLength(100);
        builder.Property(p => p.Price).HasColumnType("decimal(18,2)");

        // ✅ Seed data

        builder.HasData(
            new Product { ProductId = 1, CategoryId = 1, Name = "Iced Tea", Quantity = 100, Price = 5000 },
            new Product { ProductId = 2, CategoryId = 2, Name = "Canada Dry", Quantity = 100, Price = 2000 },
            new Product { ProductId = 3, CategoryId = 3, Name = "Whole Wheat Bread", Quantity = 100, Price = 4000 },
            new Product { ProductId = 4, CategoryId = 3, Name = "White Bread", Quantity = 100, Price = 5000 }
        );
    }
}

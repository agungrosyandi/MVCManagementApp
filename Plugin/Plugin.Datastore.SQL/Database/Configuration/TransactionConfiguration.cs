using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CoreBusiness.Model;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Plugin.Datastore.SQL.Database.Configuration;

public class TransactionConfiguration : IEntityTypeConfiguration<Transaction>
{
    public void Configure(EntityTypeBuilder<Transaction> builder)
    {
        builder.HasKey(t => t.TransactionId);

        builder.Property(t => t.ProductName).IsRequired().HasMaxLength(150);
        builder.Property(t => t.Price).HasColumnType("decimal(18,2)");
        builder.Property(t => t.TimeStamp).HasDefaultValueSql("NOW()");
    }
}

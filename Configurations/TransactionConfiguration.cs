using G_NET106_efcore_04.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace G_NET106_efcore_04.Configurations
{
    internal class TransactionConfiguration : IEntityTypeConfiguration<Transaction>
    {
        public void Configure(EntityTypeBuilder<Transaction> builder)
        {
            builder.ToTable("Transactions");
            builder.HasKey(t => t.TransactionNumber);
            builder.Property(t => t.TransactionNumber).HasMaxLength(36).ValueGeneratedNever().IsRequired();
            builder.Property(t => t.TransactionDate).IsRequired();
            builder.Property(t => t.Amount).HasColumnType("decimal(18,2)").IsRequired();
            builder.Property(t => t.TransactionType).HasConversion<string>().HasMaxLength(20).IsRequired();
            builder.Property(t => t.Note).HasMaxLength(250);
            builder.Property(t => t.AccountNumber).HasMaxLength(30).IsRequired();
        }
    }
}

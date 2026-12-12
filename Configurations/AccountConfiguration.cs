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
    internal class AccountConfiguration : IEntityTypeConfiguration<Account>
    {
        public void Configure(EntityTypeBuilder<Account> builder)
        {
            builder.ToTable("Accounts");
            builder.HasKey(a => a.AccountNumber);
            builder.Property(a => a.AccountNumber).HasMaxLength(30).ValueGeneratedNever().IsRequired();
            builder.Property(a => a.CurrentBalance).HasColumnType("decimal(18,2)").IsRequired();
            builder.Property(a => a.AccountType).HasConversion<string>().HasMaxLength(20).IsRequired();
            builder.Property(a => a.OpeningDate).IsRequired();
            builder.Property(a => a.BranchCode).HasMaxLength(20).IsRequired();
            builder.HasMany(a => a.Transactions)
                .WithOne(t => t.Account)
                .HasForeignKey(t => t.AccountNumber)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}

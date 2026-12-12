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
    internal class BranchConfiguration : IEntityTypeConfiguration<Branch>
    {
        public void Configure(EntityTypeBuilder<Branch> builder)
        {
            builder.ToTable("Branches");
            builder.HasKey(b => b.Code);
            builder.Property(b => b.Code).HasMaxLength(20).ValueGeneratedNever().IsRequired();
            builder.Property(b => b.Name).HasMaxLength(100).IsRequired();
            builder.Property(b => b.Address).HasMaxLength(250).IsRequired();
            builder.Property(b => b.PhoneNumber).HasMaxLength(20).IsRequired();
            builder.HasOne(b => b.Manager)
                .WithOne(m => m.Branch)
                .HasForeignKey<Manager>(m => m.BranchCode)
                .OnDelete(DeleteBehavior.Restrict);
            builder.HasMany(b => b.Accounts)
                .WithOne(a => a.Branch)
                .HasForeignKey(a => a.BranchCode)
                .OnDelete(DeleteBehavior.Restrict);
            builder.HasData(
                new Branch { Code = "C-01", Name = "Cairo Branch", Address = "Downtown, Cairo", PhoneNumber = "0111222333" },
                new Branch { Code = "A-02", Name = "Alexandria Branch", Address = "Raml Station, Alexandria", PhoneNumber = "0222111333" },
                new Branch { Code = "G-03", Name = "Giza Branch", Address = "El-Haram, Giza", PhoneNumber = "0333111222" }
            );
        }
    }
}

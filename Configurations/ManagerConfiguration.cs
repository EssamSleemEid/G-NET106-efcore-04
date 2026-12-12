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
    internal class ManagerConfiguration : IEntityTypeConfiguration<Manager>
    {
        public void Configure(EntityTypeBuilder<Manager> builder)
        {
            builder.ToTable("Managers");
            builder.HasKey(m => m.Id);
            builder.Property(m => m.FullName).HasMaxLength(100).IsRequired();
            builder.Property(m => m.Email).HasMaxLength(150).IsRequired();
            builder.HasIndex(m => m.Email).IsUnique();
            builder.Property(m => m.PhoneNumber).HasMaxLength(20).IsRequired();
            builder.Property(m => m.HireDate).IsRequired();
            builder.Property(m => m.BranchCode).HasMaxLength(20).IsRequired();
            builder.HasIndex(m => m.BranchCode).IsUnique();
            builder.HasData(
                new Manager { Id = 1, FullName = "essam sleem", Email = "essam.sleem@nationalbank.eg", PhoneNumber = "01001112201", HireDate = new DateOnly(2018, 3, 15), BranchCode = "C-01" },
                new Manager { Id = 2, FullName = "sleem eid", Email = "sleem.eid@nationalbank.eg", PhoneNumber = "01001112202", HireDate = new DateOnly(2019, 7, 1), BranchCode = "A-02" },
                new Manager { Id = 3, FullName = "eid hammad", Email = "eid.hammad@nationalbank.eg", PhoneNumber = "01001112203", HireDate = new DateOnly(2020, 11, 10), BranchCode = "G-03" }
            );
        }
    }
}

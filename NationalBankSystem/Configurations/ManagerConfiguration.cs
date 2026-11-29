using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NationalBankSystem.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NationalBankSystem.Configurations
{
    internal class ManagerConfiguration : IEntityTypeConfiguration<Manager>
    {
        public void Configure(EntityTypeBuilder<Manager> builder)
        {
            builder.ToTable("Managers");
            builder.HasKey(m=> m.Id);
            builder.Property(m => m.FullName).IsRequired().HasMaxLength(150);
            builder.Property(m => m.PhoneNumber).IsRequired().HasMaxLength(20);
            builder.Property(m => m.HireDate).HasColumnType("date");
            builder.Property(m => m.BranchCode).IsRequired().HasMaxLength(10);
            builder.Property(m => m.Email).IsRequired().HasMaxLength(150);
            builder.HasIndex(m => m.Email).IsUnique();
            //1 manager Per 1 branch fk on manager
            builder.HasOne(m => m.Branch)
                .WithOne(br => br.Manage)
                .HasForeignKey<Manager>(m => m.BranchCode)
                .IsRequired()
                .OnDelete(DeleteBehavior.Restrict);
            builder.HasIndex(m => m.BranchCode).IsUnique();

            //=================SEED DATA=============
            builder.HasData(new Manager
            {
                Id = 1,
                FullName = "Khaled Mansour",
                Email = "khaled.mansour@nationalbank.com",
                PhoneNumber = "01001112221",
                HireDate = new DateTime(2015, 3, 1),
                BranchCode = "CAI-01"
            },
            new Manager
            {
                Id = 2,
                FullName = "Salma Fathy",
                Email = "salma.fathy@nationalbank.com",
                PhoneNumber = "01001112222",
                HireDate = new DateTime(2018, 7, 15),
                BranchCode = "ALX-01"
            },
            new Manager
            {
                Id = 3,
                FullName = "Omar Hassan",
                Email = "omar.hassan@nationalbank.com",
                PhoneNumber = "01001112223",
                HireDate = new DateTime(2020, 1, 10),
                BranchCode = "GIZ-01"
            });
        }
    }
}

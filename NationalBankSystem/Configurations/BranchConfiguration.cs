using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NationalBankSystem.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace NationalBankSystem.Configurations
{
    internal class BranchConfiguration : IEntityTypeConfiguration<Branch>
    {
        public void Configure(EntityTypeBuilder<Branch> builder)
        {
            builder.ToTable(nameof(Branch));

            builder.HasKey(b => b.Code);
            builder.Property(b => b.Address).IsRequired().HasMaxLength(200);
            builder.Property(b => b.PhoneNumber).IsRequired().HasMaxLength(20);
            builder.Property(b => b.Code).HasMaxLength(10);
            builder.Property(b => b.Name).IsRequired().HasMaxLength(100);

            //Relationships(1 Branch:M Account) reference side
            builder.HasMany(br => br.Accounts)
                .WithOne(a => a.Branch)
                .HasForeignKey(a => a.BranchCode)
                .OnDelete(DeleteBehavior.Restrict);

            //===============SEED DATA================
            builder.HasData(new Branch
            {
                Code = "CAI-01",
                Name = "Cairo Main Branch",
                Address = "12 Tahrir Square, Cairo",
                PhoneNumber = "0225750001"
            },
            new Branch
            {
                Code = "ALX-01",
                Name = "Alexandria Branch",
                Address = "45 Corniche Road, Alexandria",
                PhoneNumber = "034840002"
            },
            new Branch
            {
                Code = "GIZ-01",
                Name = "Giza Branch",
                Address = "8 Pyramids Street, Giza",
                PhoneNumber = "023830003"
            });
           
        }
    }
}

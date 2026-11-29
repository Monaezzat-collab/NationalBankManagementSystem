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
    internal class CutomerAccountConfiguration : IEntityTypeConfiguration<CustomerAccount>
    {
        public void Configure(EntityTypeBuilder<CustomerAccount> builder)
        {
            builder.ToTable(nameof(CustomerAccount));

            //composite PK
            builder.HasKey(ca=>new {ca.CustomerId, ca.AccountNumber });

            builder.Property(ca => ca.AccountNumber).HasMaxLength(20);
            builder.Property(ca => ca.OwnershipStartDate).HasColumnType("date");

            builder.Property(ca => ca.OwnershipType)
              .HasConversion<string>()
              .HasMaxLength(20);

            builder.Property(ca => ca.AccountStatus)
                   .HasConversion<string>()
                   .HasMaxLength(20);

            //Relationships(1:M customerAccounts) >>many side
            //customer
            builder.HasOne(ca=>ca.Customer)
                .WithMany(c=>c.CustomerAccounts)
                .HasForeignKey(ca=>ca.CustomerId)
                .OnDelete(DeleteBehavior.Restrict);

            //account
            builder.HasOne(ca => ca.Account)
                .WithMany(a => a.customerAccounts)
                .HasForeignKey(ca => ca.AccountNumber)
                .OnDelete(DeleteBehavior.Cascade);

        }
    }
}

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
    internal class AccountConfiguration : IEntityTypeConfiguration<Account>
    {
        public void Configure(EntityTypeBuilder<Account> builder)
        {
            builder.HasKey(a => a.AccountNumber);
            builder.Property(a => a.CurrentBalance).HasPrecision(20, 2);
            builder.Property(a => a.AccountType);
            builder.Property(a => a.BranchCode).IsRequired();
            builder.Property(a => a.AccountNumber).HasMaxLength(20);
            builder.Property(a => a.OpeningDate).HasColumnType("date");

            builder.Property(a => a.AccountType)
                .HasConversion<string>()
                .HasMaxLength(20);

            //Relationships(1 Branch:M Account) reference side
            //builder.HasOne
            builder.HasMany(a=>a.Transactions)
                .WithOne(t=>t.Account)
                .HasForeignKey(t => t.AccountNumber)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}

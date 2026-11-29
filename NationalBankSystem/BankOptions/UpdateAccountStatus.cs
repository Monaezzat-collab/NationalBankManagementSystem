using NationalBankSystem.DbContexts;
using NationalBankSystem.Models;
using NationalBankSystem.Models.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Channels;
using System.Threading.Tasks;

namespace NationalBankSystem.BankOptions
{
    internal class UpdateAccountStatus
    {
        public static void Run()
        {
            Console.WriteLine("-----Update Account Status-----");
            using var context = new NationalBankDbContext();

            //Account Number
            string accountNumber;
            while (true)
            {
                Console.Write("Account Number  :   ");
                accountNumber = (Console.ReadLine() ?? string.Empty).Trim();
                if (Validators.IsValidAccountNumber(accountNumber)) break;
                Console.WriteLine("  ! Use letters, digits and '-' only (max 20 characters).");
            }

            //Customer id
            int customerId;
            while (true) 
            {
                Console.Write("Customer Id   : ");
                if (Validators.TryParsePositiveInt(Console.ReadLine(), out customerId)) break;
            }

            //link must be exists
            CustomerAccount? link = context.Set<CustomerAccount>()
                .FirstOrDefault(ca => ca.AccountNumber == accountNumber && ca.CustomerId ==customerId);

            if (link == null)
            {
                Console.WriteLine($"Customer {customerId} is not Linked to account {accountNumber}.");
                return;
            }

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine($"Current status: {link.AccountStatus}");
            Console.ResetColor();

            //new status
            Console.WriteLine("New Status: ");
            Console.WriteLine("   1) Active");
            Console.WriteLine("   2) Closed");

            int statusChoise;
            while (true)
            {
                Console.Write("   Choise:  ");
                if(Validators.TryParseChoice(Console.ReadLine(),1,2,out  statusChoise)) break;
                Console.WriteLine("! Please enter 1 or 2.");
            }
            
            AccountStatus newStatus = statusChoise == 1 ?
                AccountStatus.Active:AccountStatus.Closed;
            if (newStatus ==link.AccountStatus)
            {

                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine($"The status is already {newStatus}. Nothing changed.");
                Console.ResetColor();
                return;
            }

            link.AccountStatus= newStatus;
            context.SaveChanges();

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"Status updated to {newStatus}.");
            Console.ResetColor();
        }
        
    }
}
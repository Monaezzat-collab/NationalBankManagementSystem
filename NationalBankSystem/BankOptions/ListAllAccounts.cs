using Microsoft.EntityFrameworkCore;
using NationalBankSystem.DbContexts;
using NationalBankSystem.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Channels;
using System.Threading.Tasks;

namespace NationalBankSystem.BankOptions
{
    internal class ListAllAccounts
    {
        public static void Run()
        {
            using var context = new NationalBankDbContext();
            //Eager Loading (one q loads customers, links, accounts, branches)

            List<Customer> customers = context.Set<Customer>()
               .AsNoTracking()

               .Include(c => c.CustomerAccounts)
               .ThenInclude(ca => ca.Account)
               .ThenInclude(a => a.Branch)
               .OrderBy(a => a.Id)
               .ToList();

            Console.WriteLine("-------All Customer------");
            Console.WriteLine();

            if (customers.Count==0)
            {
                Console.WriteLine("(No Customers yet - use option 1 to add customer.)");
                return;
            }

            foreach (Customer customer in customers) 
            {
                
                Console.WriteLine($"{customer.Id} {customer.FullName} ({customer.CustomerType})");

                if (customer.CustomerAccounts.Count==0)
                {
                    Console.WriteLine("(no accounts)");
                    continue;
                }
                foreach ( CustomerAccount link in customer.CustomerAccounts.OrderBy(ca => ca.AccountNumber))
                {
                    Account account = link.Account;
                    Console.WriteLine($"      {account.AccountNumber,-9} {account.AccountType,-9} Balance: {account.CurrentBalance,12:N2}   " +
                    $"{link.OwnershipType,-8} {link.AccountStatus,-7} @ {account.Branch.Name}");
                }
                
            }
        }
    }
}

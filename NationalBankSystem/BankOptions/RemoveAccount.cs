using Microsoft.EntityFrameworkCore;
using NationalBankSystem.DbContexts;
using NationalBankSystem.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NationalBankSystem.BankOptions
{
    internal class RemoveAccount
    {
        public  static void Run()
        {
            Console.WriteLine("--- Remove Account From Customer ---");
            using var context = new NationalBankDbContext();


            //account number
            string accountNumber;
            while (true)
            {
                Console.WriteLine("Account Number  : ");
                accountNumber = (Console.ReadLine()?? string.Empty).Trim();
                if (Validators.IsValidAccountNumber(accountNumber)) break;
                Console.WriteLine("! Use letters, digits and '-' only (max 20 characters).");
            }

            //customer Id
            int customerId;
            while (true) 
                {
                Console.Write("Customer Id    : ");
                if (Validators.TryParsePositiveInt(Console.ReadLine(), out customerId)) break;
                {
                    Console.WriteLine("!Please enter a valid customer number (1 or more).");

                    //must exist
                    CustomerAccount? match = context.Set<CustomerAccount>()
                        .FirstOrDefault(ca=>ca.AccountNumber==accountNumber&&ca.CustomerId==customerId);
                    if (match == null) 
                    {
                        Console.WriteLine($"Cutomer {customerId} is not linked to account {accountNumber}.");
                        return;
                    }
                    context.Set<CustomerAccount>().Remove(match) ;

                    // 4) Business rule: if this was the LAST owner, the account is removed too

                    bool hasOtherOwners = context.Set<CustomerAccount>()
                        .Any(ca => ca.AccountNumber == accountNumber && ca.CustomerId != customerId);
                    bool accountRemoved = false;
                    bool keptBecauseOfTransaction = false;

                    if(!hasOtherOwners)
                    {
                        bool hasTransaction=context.Set<Transaction>().Any(t=>t.AccountNumber==accountNumber);

                        if (hasTransaction)
                        {
                            keptBecauseOfTransaction = true;
                        }
                        else
                        {
                            Account account=context.Set<Account>()
                                .First(a=>a.AccountNumber==accountNumber);
                            context.Set<Account>().Remove(account);
                            accountRemoved = true;
                        }
                    }

                    // One SaveChanges = one database transaction: the link and the account are removed together
                    context.SaveChanges();

                    Console.WriteLine();
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine("  Ownership link deleted.");

                    if (accountRemoved)
                    {
                        Console.ForegroundColor = ConsoleColor.Cyan;
                        Console.WriteLine
                            ($"      That was the last owner - account '{accountNumber}' was also removed.");
                    }
                    else if (keptBecauseOfTransaction)
                    {
                        Console.ForegroundColor = ConsoleColor.Yellow;
                        Console.WriteLine($"      That was the last owner, but account '{accountNumber}' has transactions, so it was kept.");
                    }
                    Console.ResetColor();
                    
                }
            }

        }
    }
}

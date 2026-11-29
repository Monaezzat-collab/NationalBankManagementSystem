using Microsoft.EntityFrameworkCore;
using NationalBankSystem.DbContexts;
using NationalBankSystem.Models;
using NationalBankSystem.Models.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NationalBankSystem.BankOptions
{
    internal class OpenAccount
    {
        public static void Run()
        {
            Console.WriteLine("--- Open New Account ---");
            using var context = new NationalBankDbContext();

            // 1) Account number
            string accountNumber;
            while (true)
            {
                Console.Write("Account Number : ");
                accountNumber = (Console.ReadLine() ?? "").Trim();
                if (Validators.IsValidAccountNumber(accountNumber)) break;
                {
                    Console.WriteLine("  ! Use letters, digits and '-' only (max 20 characters).");

                }
            }

            // 2) Account type
            Console.WriteLine("Account Type:");
            Console.WriteLine("    1) Savings");
            Console.WriteLine("    2) Current");
            Console.WriteLine("    3) Business");
            int typeChoice;
            while (true)
            {
                Console.Write("  Choice: ");
                if (Validators.TryParseChoice(Console.ReadLine(), 1, 3, out typeChoice)) break;
                Console.WriteLine("  ! Please enter 1, 2 or 3.");
            }
            AccountType accountType = typeChoice switch
            {
                1 => AccountType.Savings,
                2 => AccountType.Current,
                _ => AccountType.Business
            };

            // 3) Branch code
            string branchCode;
            while (true)
            {
                Console.Write("Branch Code    : ");
                branchCode = (Console.ReadLine() ?? "").Trim().ToUpper();
                if (Validators.IsValidBranchCode(branchCode)) break;
                Console.WriteLine("  ! Branch code is required (max 10 characters).");
            }

            // 4) Customer id
            int customerId;
            while (true)
            {
                Console.Write("Customer Id    : ");
                if (Validators.TryParsePositiveInt(Console.ReadLine(), out customerId)) break;
                Console.WriteLine("  ! Please enter a valid customer number (1 or more).");
            }

            // 5) Ownership role
            Console.WriteLine("Ownership Role:");
            Console.WriteLine("    1) Primary");
            Console.WriteLine("    2) CoHolder");

            int roleChoice;
            while (true)
            {
                Console.Write("  Choice: ");
                if (Validators.TryParseChoice(Console.ReadLine(), 1, 2, out roleChoice)) break;
                Console.WriteLine("  ! Please enter 1 or 2.");
            }
            OwnershipType role = roleChoice == 1 ? OwnershipType.Primary : OwnershipType.CoHolder;

            // 6) Business rule: the branch AND the customer must exist before creating the account
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine($"Validating branch '{branchCode}' and customer #{customerId}...");
            Console.ResetColor();

            Branch? branch = context.Set<Branch>().FirstOrDefault(b => b.Code == branchCode);
            if (branch == null)
            {
                Console.WriteLine($"Branch '{branchCode}' does not exist. Account was not created.");
                return;
            }

            //customer must be exists 
            Customer? customer=context.Set<Customer>().FirstOrDefault(c=>c.Id== customerId);
            if (customer == null)
            {
                Console.WriteLine($"Customer {customerId} Does not exist. Account was not created.");
                return;
            }

            // account already exists
            Account? account = context.Set<Account>()
                .Include(a => a.customerAccounts)
                .FirstOrDefault(a => a.AccountNumber== accountNumber);

            if (account==null)
            {
                if (role==OwnershipType.CoHolder)
                {
                    Console.WriteLine("A new account must start with a Primary owner. A CoHolder can only join an existing account.");
                    return;
                }

                account = new Account
                {
                    AccountNumber = accountNumber,
                    AccountType = accountType,
                    CurrentBalance = 0m,
                    OpeningDate = DateTime.Today,
                    BranchCode = branch.Code
                };
                context.Set<Account>().Add(account);
            }
            else
            {
                //existing account
                string? problem = null;

                if (account.BranchCode != branch.Code)
                    problem = $"Account '{accountNumber}' already exists at branch '{account.BranchCode}'.";

                else if (account.AccountType != accountType)
                    problem = $"Account '{accountNumber}' already exists as a {account.AccountType} account.";

                else if (account.customerAccounts.Any(ca => ca.CustomerId == customerId))
                    problem = $"Customer {customerId} is already linked to account '{accountNumber}'.";

                else if (role == OwnershipType.Primary && account.customerAccounts.Any(ca => ca.OwnershipType == OwnershipType.Primary))
                    problem = $"Account '{accountNumber}' already has a Primary owner. Add this customer as CoHolder.";

                if (problem != null)
                {
                    Console.WriteLine(problem);
                    return;
                }
            }

            bool isNewAccount = context.Entry(account).State == EntityState.Added;

            // 8) Link the customer to the account
            context.Set<CustomerAccount>().Add(new CustomerAccount
            {
                CustomerId = customerId,
                AccountNumber = accountNumber,
                OwnershipType = role,
                OwnershipStartDate = DateTime.Today,
                AccountStatus = AccountStatus.Active
            });

            context.SaveChanges();

            string roleText = role == OwnershipType.Primary ? "Primary owner" : "CoHolder";
            Console.ForegroundColor = ConsoleColor.Green;
            if (isNewAccount)
                Console.WriteLine($"Account '{accountNumber}' created and linked to customer {customerId} as {roleText}.");
            else
                Console.WriteLine($"Customer {customerId} linked to existing account '{accountNumber}' as {roleText}.");
            Console.ResetColor();
        }
    }
}


using Microsoft.EntityFrameworkCore;
using NationalBankSystem.DbContexts;
using NationalBankSystem.Models;
using NationalBankSystem.BankOptions;
namespace NationalBankSystem
{
    internal class Program
    {
         static void Main(string[] args)
        {
            try
            {
                using (var context = new NationalBankDbContext())
                {
                    context.Database.Migrate();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Could not connect to the database: " + (ex.InnerException?.Message ?? ex.Message));
                return;
            }

            while (true)
            {
                Console.Clear();
                Console.WriteLine("==========================================");
                Console.WriteLine("    National Bank - Management");
                Console.WriteLine("==========================================");
                Console.WriteLine("  1) Add a new Customer");
                Console.WriteLine("  2) Open a new Account for a Customer");
                Console.WriteLine("  3) Update Account Status (Active / Closed)");
                Console.WriteLine("  4) Remove an Account from a Customer");
                Console.WriteLine("  5) List all Customers (with accounts)");
                Console.WriteLine("  0) Exit");
                Console.WriteLine("------------------------------------------");
                Console.Write("  Enter choice: ");

                // Letters or empty input are rejected, so they can never crash the app
                if (!Validators.TryParseChoice(Console.ReadLine(), 0, 5, out int choice))
                {
                    Console.WriteLine("  ! Invalid choice. Please enter a number from the menu (0-5).");
                    Console.Write("Press any key to return to the menu...");
                    Console.ReadKey(true);
                    continue;
                }
                //Break a Loop
                if (choice == 0)
                {
                    Console.WriteLine("  Goodbye!");
                    break; 
                }

                Console.Clear();

                try
                {
                    switch (choice)
                    {
                        case 1: AddCustomer.Run(); break;
                        case 2: OpenAccount.Run(); break;
                        case 3: UpdateAccountStatus.Run(); break;
                        case 4: RemoveAccount.Run(); break;
                        case 5: ListAllAccounts.Run(); break;
                    }
                }
                catch (DbUpdateException ex)
                {
                    Console.WriteLine("  ! Database error: " + (ex.InnerException?.Message ?? ex.Message));
                }
                catch (Exception ex)
                {
                    Console.WriteLine("  ! Something went wrong: " + ex.Message);
                }

                Console.Write("Press any key to return to the menu...");
                Console.ReadKey(true);
            }
        }
    }
}

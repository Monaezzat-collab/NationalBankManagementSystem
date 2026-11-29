using Microsoft.IdentityModel.Tokens;
using NationalBankSystem.DbContexts;
using NationalBankSystem.Models;
using NationalBankSystem.Models.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Channels;
using System.Threading.Tasks;

namespace NationalBankSystem.BankOptions
{
    internal class AddCustomer
    {
        public  static void Run()
        {
            Console.WriteLine("------Add New Customer------");
            using var context = new NationalBankDbContext();


            //Full Name with validation
            string fullName;
                while (true)
                {
                    Console.Write("Full Name :  ");
                     fullName = (Console.ReadLine() ?? string.Empty).Trim();

                if (Validators.IsValidFullName(fullName)) break; 
                    {
                        Console.ForegroundColor = ConsoleColor.Red; Console.WriteLine("  ! Full name must be between 3 and 100 characters.");
                        Console.ResetColor();
                    }
                }
            
                

                //NationalId 
                string nationalId;
                while (true)
                {
                    Console.Write("National Id : ");
                    nationalId = (Console.ReadLine() ?? string.Empty).Trim();

                    if (!Validators.IsValidNationalId(nationalId))
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("  ! National ID must be exactly 14 digits.");
                        Console.ResetColor();
                        continue;
                    }
                    if (context.Set<Customer>().Any(cu => cu.NationalId == nationalId))
                    {
                        
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("  ! A customer with this National ID already exists.");
                        Console.ResetColor();
                        continue;
                        
                    }
                    break;

                }

                //Date of birth
                DateTime dateOfBirth;
                Console.WriteLine("  (format: yyyy-MM-dd)");
                while (true) 
                {
                    Console.Write("Date Of Birth :   ");
                    if (!Validators.TryParseDate(Console.ReadLine(),out dateOfBirth))
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("  ! Invalid date. Please use the format yyyy-MM-dd.");
                        Console.ResetColor();
                        continue;
                    }
                    if (!Validators.IsValidBirthDate(dateOfBirth))
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("! Date of birth must be between 1900 and today.");
                        Console.ResetColor();
                        continue;
                    }
                    break;
                }

                //Email

                string email;

                while (true) 
                {
                    Console.Write("Email      : ");
                    email = (Console.ReadLine() ?? string.Empty).Trim();
                    if (Validators.IsValidEmail(email)) 
                    break;
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("  ! Invalid email. Example: name@example.com");
                    Console.ResetColor();
                }

                //Phone
                string phone;
                while (true) 
                {
                    Console.Write("Phone      :");
                    phone = (Console.ReadLine() ?? string.Empty).Trim();
                    if (Validators.IsValidPhone(phone)) break;
                        {
                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.WriteLine("  ! Phone must be 10-15 digits (numbers only).");
                            Console.ResetColor();
                        }
                }

            //Address
                string address;
                while (true)
                {
                    Console.Write("Address      :");
                    address= (Console.ReadLine() ?? string.Empty).Trim();
                    if (Validators.IsValidAddress(address)) break;
                    {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("  ! Address must be between 5 and 200 characters.");
                    Console.ResetColor();
                    }
                }

                //Customer Type
                Console.WriteLine("Customer Type :    ");
                Console.WriteLine("   1) Individual");
                Console.WriteLine("   2) Business");

                int typeChoise;
                while (true)
                {
                    Console.Write("   Choise: ");
                    if (Validators.TryParseChoice(Console.ReadLine(), 1, 2, out typeChoise))
                        break;
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("  ! Please enter 1 or 2.");
                    Console.ResetColor();
                }
            CustomerType customerType = typeChoise == 1 ?
                        CustomerType.Individual : CustomerType.Business;

                    var customer = new Customer
                    {
                        FullName = fullName,
                        NationalId=nationalId,
                        DateOfBirth=dateOfBirth,
                        Email = email,
                        PhoneNumber = phone,
                        Address=address,
                        CustomerType=customerType
                    };

                    context.Set<Customer>().Add(customer); 
                    context.SaveChanges();

                    Console.WriteLine();
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine($"Customer '{fullName}' added successfully with Id {customer.Id}.");
                    Console.ResetColor();
        }

    }
}
    

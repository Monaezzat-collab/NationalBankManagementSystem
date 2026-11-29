using NationalBankSystem.Models.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NationalBankSystem.Models
{
    internal class Customer
    {
        public int Id { get; set; } = default!;
        public string Address { get; set; } = default!;
        public DateTime DateOfBirth { get; set; }
        public string FullName { get; set; } = default!;
        public string Email { get; set; } = default!;
        public string PhoneNumber { get; set; } = default!;
        public CustomerType CustomerType { get; set; }
        public string NationalId { get; set; } = default!;


        //(M Accounts:M Customers) >> (1 customer: M CustomerAccount) 1 side, collection side
        public ICollection<CustomerAccount> CustomerAccounts { get; set; } 
               = new HashSet<CustomerAccount>();


    }
}

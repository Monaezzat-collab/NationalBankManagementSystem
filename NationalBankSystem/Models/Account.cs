using NationalBankSystem.Models.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NationalBankSystem.Models
{
    internal class Account
    {
        public string AccountNumber { get; set; } = default!;
        public decimal CurrentBalance { get; set; }
        public AccountType AccountType { get; set; }
        public DateTime OpeningDate { get; set; }

        //RELATIONSHIPS
        public string BranchCode { get; set; } = default!;
        public Branch Branch { get; set; } = default!;

        public ICollection<Transaction> Transactions { get; set; } = new HashSet<Transaction>();
        //(M Accounts:M Customers) >> (1 account: M CustomerAccount) 1 side, collection side
        public ICollection<CustomerAccount> customerAccounts { get; set; } 
            = new HashSet<CustomerAccount>();
    }
}

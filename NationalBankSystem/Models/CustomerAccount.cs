using NationalBankSystem.Models.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NationalBankSystem.Models
{
    internal class CustomerAccount
    {
        public OwnershipType OwnershipType { get; set; }
        public AccountStatus AccountStatus { get; set; }
        public DateTime OwnershipStartDate { get; set; }
        //(M Accounts:M Customers) >> (1 customer: M CustomerAccount) M side, Reference side & Fk
        public int CustomerId { get; set; } = default!;

        public string AccountNumber { get; set; } = default!;

        public Customer Customer { get; set; } = default!;
        public Account Account { get; set; } = default!;
    }
}

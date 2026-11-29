using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NationalBankSystem.Models
{
    internal class Branch
    {
        public string Code { get; set; } = default!;
        public string Name { get; set; } = default!;
        public string Address { get; set; } = default!;
        public string PhoneNumber { get; set; } = default!;


        //RELATIONSHIPS  (Navigation Properties)
        //Manage(1:1 Mandatory)
        public Manager? Manage { get; set; } 

        //Belong(1 Branch:M Accounts) >> collection side
        public ICollection<Account> Accounts { get; set; } = new HashSet<Account>();

    }
}

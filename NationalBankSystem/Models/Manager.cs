using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NationalBankSystem.Models
{
    internal class Manager
    {
        public int Id { get; set; }
        public string FullName { get; set; } = default!;
        public string Email { get; set; } = default!;
        public string PhoneNumber { get; set; } = default!;
        public DateTime HireDate { get; set; }

        //RELATIONSHIPS
        public string BranchCode { get; set; } = default!;
        public Branch Branch { get; set; } = default!;

    }
}

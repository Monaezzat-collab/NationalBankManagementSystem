using NationalBankSystem.Models.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NationalBankSystem.Models
{
    internal class Transaction
    {
        public int Id { get; set; }
        public DateTime TransactionDate { get; set; }
        public decimal Amount { get; set; }
        public TransactionType TransactionType { get; set; } 
        public string? Note { get; set; }

        //relationship (1 account: M transactions) referecne side
        public string AccountNumber { get; set; } = default!;
        public Account Account { get; set; }=default!;
    }
}

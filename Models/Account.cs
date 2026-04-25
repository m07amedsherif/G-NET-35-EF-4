using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace G_NET_35_EF_4.Models
{
    public class Account
    {
        public string AccountNumber { get; set; }
        public decimal CurrentBalance { get; set; }
        public string AccountType { get; set; }
        public DateTime OpeningDate { get; set; }

        public string BranchCode { get; set; }
        public Branch Branch { get; set; }

        public List<Transaction> Transactions { get; set; } = new();
        public List<CustomersAccounts> _CustomersAccounts { get; set; } = new();
    }
}

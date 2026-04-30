using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace Bank_system
{
    public enum TransactionType
    {
        Deposit,
        Withdraw,
        Transfer,
        Loan,
        LoanPayment
    }
}
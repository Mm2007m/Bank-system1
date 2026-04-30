using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bank_system
{
    public class Transaction
    {
        public int AccNum { get; set; }
        public double Amount { get; set; }
        public TransactionType Type { get; set; }

        public Transaction(int accNum, double amount, TransactionType type)
        {
            AccNum = accNum;
            Amount = amount;
            Type = type;
        }
    }
}
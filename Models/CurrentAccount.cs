using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bank_system
{
    public class CurrentAccount : Account
    {
        public double Overdraft { get; set; }

        public CurrentAccount(int accNum, double balance, double overdraft)
            : base(accNum, balance)
        {
            Overdraft = overdraft;
        }
    }
}
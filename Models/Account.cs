using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Bank_system;

namespace Bank_system
{
    public class Account
    {
        public int AccNum { get; set; }
        public double Balance { get; set; }
        public double Loan { get; set; } = 0;

        public Account(int accNum, double balance)
        {
            AccNum = accNum;
            Balance = balance;
        }

        public void Deposit(double amount)
        {
            Balance += amount;
        }

        public virtual bool Withdraw(double amount)
        {
            if (amount <= Balance)
            {
                Balance -= amount;
                return true;
            }
            return false;
        }
        public void TakeLoan(double amount)
        {
            Loan += amount;
        }

        public double GetLoanWithInterest(double rate)
        {
            return Loan + (Loan * rate);
        }
    }
}
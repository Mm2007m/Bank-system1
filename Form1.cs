using Bank_system;
using System;
using System.Windows.Forms;

namespace Bank_system1
{
    public partial class Form1 : Form
    {
        Bank bank = new Bank();
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            int[] accNums = { 2007, 7070, 2000, 2008 };
            double[] balances = { 5000, 3000, 7000, 50000 };

            for (int i = 0; i < accNums.Length; i++)
            {
                Account acc = new SavingsAccount(accNums[i], balances[i], 0.1);
                bank.AddAccount(acc);
            }
        }

        private void btnDeposit_Click(object sender, EventArgs e)
        {
            int acc = int.Parse(txtAccNum.Text);
            double amount = double.Parse(txtAmount.Text);

            bank.Deposit(acc, amount);
            MessageBox.Show("Deposit Done");
        }

        private void btnWithdraw_Click(object sender, EventArgs e)
        {
            int acc = int.Parse(txtAccNum.Text);
            double amount = double.Parse(txtAmount.Text);

            if (bank.Withdraw(acc, amount))
                MessageBox.Show("Withdraw Done");
            else
                MessageBox.Show("Insufficient Balance ");
        }

        private void btnTransfer_Click(object sender, EventArgs e)
        {
            int fromAcc = int.Parse(txtAccNum.Text);
            int toAcc = int.Parse(txtToAcc.Text);
            double amount = double.Parse(txtAmount.Text);

            if (bank.Transfer(fromAcc, toAcc, amount))
                MessageBox.Show("Transfer Done ");
            else
                MessageBox.Show("Transfer Failed ");
        }

        private void btnBalance_Click(object sender, EventArgs e)
        {
            int acc = int.Parse(txtAccNum.Text);
            double balance = bank.GetBalance(acc);

            if (balance != -1)
                MessageBox.Show("Balance: " + balance);
            else
                MessageBox.Show("Account Not Found ");
        }

        private void btnTakeLoan_Click(object sender, EventArgs e)
        {
            int acc = int.Parse(txtAccNum.Text);
            double loan = double.Parse(txtLoan.Text);

            bank.TakeLoan(acc, loan); 

            MessageBox.Show("Loan Taken \nAmount: " + loan);
        }

        private void btnPayLoan_Click(object sender, EventArgs e)
        {
            int acc;
            double amount;

           
            if (!int.TryParse(txtAccNum.Text, out acc))
            {
                MessageBox.Show("Invalid account number ");
                return;
            }

            if (!double.TryParse(txtLoan.Text, out amount))
            {
                MessageBox.Show("Invalid amount");
                return;
            }

       
            if (bank.PayLoan(acc, amount))
                MessageBox.Show("Loan Paid");
            else
                MessageBox.Show("Failed ");
        }

        private void btnShowAll_Click(object sender, EventArgs e)
        {
            MessageBox.Show(bank.ShowAllAccounts());
        }
    }
    
}

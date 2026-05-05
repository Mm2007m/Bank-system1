using System.IO;
using System.Windows.Forms;

namespace Bank_system
{
  public class Bank
    {
      public Account[] accounts = new Account[100];
      public double[] loans = new double[100];
      public int count = 0;

        public void AddAccount(Account acc)
        {
            accounts[count] = acc;
            loans[count] = 0;
            count++;
        }

        public Account GetAccount(int accNum)
        {
            for (int i = 0; i < count; i++)
            {
                if (accounts[i].AccNum == accNum)
                    return accounts[i];
            }
            return null;
        }

        public bool Deposit(int accNum, double amount)
        {
            Account acc = GetAccount(accNum);
            if (acc != null)
            {
                acc.Deposit(amount);
                return true;
            }
            return false;
        }
        public bool Withdraw(int accNum, double amount)
        {
            Account acc = GetAccount(accNum);
            if (acc != null)
            {
                return acc.Withdraw(amount);
            }
            return false;
        }

        public bool Transfer(int fromAcc, int toAcc, double amount)
        {
            Account sender = GetAccount(fromAcc);
            Account receiver = GetAccount(toAcc);

            if (sender != null && receiver != null)
            {
                if (sender.Withdraw(amount))
                {
                    receiver.Deposit(amount);
                    return true;
                }
            }
            return false;
        }

        public double GetBalance(int accNum)
        {
            Account acc = GetAccount(accNum);
            if (acc != null)
                return acc.Balance;

            return -1;
        }

        public bool TakeLoan(int accNum, double amount)
        {
            for (int i = 0; i < count; i++)
            {
                if (accounts[i].AccNum == accNum)
                {
                    loans[i] += amount; 

                    accounts[i].Deposit(amount);

                    MessageBox.Show("Loan granted ");
                    return true;
                }
            }

            MessageBox.Show("Account not found ");
            return false;
        }
        public bool PayLoan(int accNum, double amount)
        {
            for (int i = 0; i < count; i++)
            {
                if (accounts[i].AccNum == accNum)
                {
                    if (loans[i] <= 0)
                    {
                        MessageBox.Show("No loan to pay ");
                        return false;
                    }

                    if (amount > loans[i])
                    {
                        MessageBox.Show("Amount exceeds remaining loan ");
                        return false;
                    }

                    if (accounts[i].Balance < amount)
                    {
                        MessageBox.Show("Not enough balance ");
                        return false;
                    }

                    accounts[i].Withdraw(amount);
                    loans[i] -= amount;

                    MessageBox.Show("Payment done\nRemaining loan: " + loans[i]);

                    return true;
                }
            }

         
            MessageBox.Show("Account not found ");
            return false;
        }

        public void LoadData()
        {
            if (!File.Exists("accounts.txt"))
                return;

            StreamReader r = new StreamReader("accounts.txt");
            string line;

            while ((line = r.ReadLine()) != null)
            {
                string[] data = line.Split(',');

                int accNum = int.Parse(data[0]);
                double balance = double.Parse(data[1]);
                double loan = double.Parse(data[2]);

                accounts[count] = new SavingsAccount(accNum, balance, 0.1);
                loans[count] = loan;
                count++;
            }

            r.Close();
        }
        public string ShowAllAccounts()
        {
            string result = "";

            for (int i = 0; i < count; i++)
            {
                result += "Acc: " + accounts[i].AccNum +
                          " | Balance: " + accounts[i].Balance + "\n";
            }

            return result;
        }
    }
}

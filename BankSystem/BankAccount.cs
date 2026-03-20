using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Console;


namespace BankSystem
{
    class BankAccount : IBankOperations
    {
        private double balance;
        private string pin;
        private List<string> transactions = new List<string>();

        public string AccountNumber { get; set; }

        // Constructor
        public BankAccount(string accNo, string pinCode)
        {
            AccountNumber = accNo;
            pin = pinCode;
            balance = 0;
        }

        // PIN Authentication
        public bool Authenticate(string inputPin)
        {
            return pin == inputPin;
        }

        // Deposit
        public void Deposit(double amount)
        {
            if (amount <= 0)
                throw new Exception("Deposit amount must be greater than 0.");

            balance += amount;
            transactions.Add($"Deposited: {amount}");
            WriteLine("Deposit successful.");
        }

        // Withdraw
        public void Withdraw(double amount)
        {
            if (amount <= 0)
                throw new Exception("Withdrawal amount must be greater than 0.");

            if (amount > balance)
                throw new Exception("Insufficient funds.");

            balance -= amount;
            transactions.Add($"Withdrawn: {amount}");
           WriteLine("Withdrawal successful.");
        }

        // Check Balance
        public void CheckBalance()
        {
            WriteLine($"Current Balance: {balance}");
        }
        public double GetBalance()
        {
            return balance;
        }

        // Transfer (Extra Feature)
        public void Transfer(BankAccount receiver, double amount)
        {
            if (amount <= 0)
                throw new Exception("Transfer amount must be greater than 0.");

            if (amount > balance)
                throw new Exception("Insufficient funds for transfer.");

            this.balance -= amount;
            receiver.balance += amount;

            transactions.Add($"Transferred {amount} to {receiver.AccountNumber}");
            receiver.transactions.Add($"Received {amount} from {this.AccountNumber}");

            Console.WriteLine("Transfer successful.");
        }

        // Transaction History
        public void ShowTransactions()
        {
            Console.WriteLine("\n--- Transaction History ---");
            foreach (var t in transactions)
            {
                Console.WriteLine(t);
            }
        }
    }
}
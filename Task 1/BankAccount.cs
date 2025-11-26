using System;

namespace Task_1
{
    internal class BankAccount
    {
        private string accountNumber;
        private double balance;

        public string AccountNumber
        {
            get { return accountNumber; }
        }

        public double Balance
        {
            get { return balance; }
            private set
            {
                if (value <= 0)
                {
                    throw new ArgumentException("Balance cannot be zero or negative.");
                }
                balance = value;
            }
        }

        public BankAccount(string accNo, double initialBalance)
        {
            accountNumber = accNo;
            Balance = initialBalance;
        }

        public void Deposit(double amount)
        {
            if (amount <= 0)
            {
                Console.WriteLine("Deposit amount must be greater than zero.");
                return;
            }

            balance += amount;
            Console.WriteLine("Deposited: " + amount);
        }

        public void Withdraw(double amount)
        {
            if (amount <= 0)
            {
                Console.WriteLine("Withdraw amount must be greater than zero.");
                return;
            }

            if (amount > balance)
            {
                Console.WriteLine("Not enough balance.");
                return;
            }

            balance -= amount;
            Console.WriteLine("Withdrawn: " + amount);
        }
    }
}

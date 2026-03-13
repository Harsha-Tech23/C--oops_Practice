using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp1
{
    internal class BankAccount
    {
        public string AccountNo { get; set; }
        public string Owner { get; set; }
        public double Balance { get; set; }

        public BankAccount()
        {
            AccountNo = "000";
            Owner = "Unknown";
            Balance = 0;
        }

        public BankAccount(string accNo, string owner, double balance)
        {
            AccountNo = accNo;
            Owner = owner;
            Balance = balance;
        }

        public void Deposit(double amount)
        {
            if (amount > 0)
            {
                Balance += amount;
                Console.WriteLine("Deposit Successful");
            }
            else
            {
                Console.WriteLine("Invalid Deposit Amount");
            }
        }

        public void Withdraw(double amount)
        {
            if (amount > 0 && amount <= Balance)
            {
                Balance -= amount;
                Console.WriteLine("Withdrawal Successful");
            }
            else
            {
                Console.WriteLine("Invalid Withdrawal");
            }
        }

        public override string ToString()
        {
            return $"AccountNo: {AccountNo}, Owner: {Owner}, Balance: {Balance}";
        }
    }
}

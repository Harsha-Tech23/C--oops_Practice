using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp1
{
    internal class SavingsAccount:BankAccount
    {
        public double InterestRate { get; set; }

        public SavingsAccount(string accNo, string owner, double balance, double rate)
            : base(accNo, owner, balance)
        {
            InterestRate = rate;
        }

        public override string ToString()
        {
            return base.ToString() + $", Interest Rate: {InterestRate}";
        }
    }
}

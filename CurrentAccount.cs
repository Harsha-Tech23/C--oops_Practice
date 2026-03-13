using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp1
{
    internal class CurrentAccount:BankAccount
    {
        public double OverdraftLimit { get; set; }

        public CurrentAccount(string accNo, string owner, double balance, double limit)
            : base(accNo, owner, balance)
        {
            OverdraftLimit = limit;
        }

        public override string ToString()
        {
            return base.ToString() + $", Overdraft Limit: {OverdraftLimit}";
        }
    }
}

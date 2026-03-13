// See https://aka.ms/new-console-template for more information

using System;

namespace ConsoleApp1
{
    class Program
    {
        static void Main()
        {
            SavingsAccount sa = new SavingsAccount("101", "Harsha", 5000, 5);

            sa.Deposit(1000);
            sa.Withdraw(2000);

            Console.WriteLine(sa);

            Console.WriteLine();

            CurrentAccount ca = new CurrentAccount("202", "Hrushi", 3000, 2000);

            ca.Deposit(500);
            ca.Withdraw(1000);

            Console.WriteLine(ca);
        }
    }
}

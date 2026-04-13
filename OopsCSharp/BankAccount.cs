using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OopsCSharp
{
    internal class BankAccount
    {
        public int AccountNumber;
        public double Balance;

        public void Deposit(double amount)
        {
            Balance += amount;
        }

        public void DisplayBalance()
        {
            Console.WriteLine("Balance: " + Balance);
        }
    }
}

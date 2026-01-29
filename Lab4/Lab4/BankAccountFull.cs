using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab4
{
    internal class BankAccountFull
    {
        private decimal _balance;
        public void Deposit (decimal amount)
        {
            _balance += amount;
            Console.WriteLine($"Deposite: {amount}");
        }
        public void Withdraw (decimal amount)
        {
            if (amount > _balance)
            {
                Console.WriteLine("Not enough balance");
                return;
            }
            _balance -= amount;
            Console.WriteLine($"Withdraw: {amount}");
        }
        public decimal GetBalance()
        {
            return _balance;
        }
    }
}

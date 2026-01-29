using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab4
{
    internal class BankCard
    {
        private string _userFinKod;
        private string _cardNumber;
        private DateTime _expirationDate;
        private string _cvv;
        private decimal _balance;

        public string UserFinKod
        {
            get { return _userFinKod; }
            set { _userFinKod = value; }
        }

        public string CardNumber
        {
            get { return _cardNumber; }
            set
            {
                if (value.Length != 16)
                {
                    Console.WriteLine("Card number must be 16 digits!");
                    return;
                }
                _cardNumber = value;
            }
        }

        public DateTime ExpirationDate
        {
            get { return _expirationDate; }
            set
            {
                if (value < DateTime.Now)
                {
                    Console.WriteLine("Expiration date cannot be in the past!");
                    return;
                }
                _expirationDate = value;
            }
        }

        public string CVV
        {
            get { return _cvv; }
            set
            {
                if (value.Length != 3)
                {
                    Console.WriteLine("CVV must be 3 digits!");
                    return;
                }
                _cvv = value;
            }
        }

        public decimal Balance
        {
            get { return _balance; }
        }

        public BankCard()
        {
            _balance = 0;
        }

        public void PrintCardInfo()
        {
            Console.WriteLine($"FinKod: {UserFinKod}, Card: {CardNumber}, Expiration: {ExpirationDate.ToShortDateString()}, CVV: {CVV}, Balance: {Balance}");
        }
    }
}

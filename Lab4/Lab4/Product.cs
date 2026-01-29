using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab4
{
    internal class Product
    {
        private int _stock;
        public int Stock
        {
            get { return _stock; }
        }

        public void AddStock(int amount) 
        {
            _stock += amount;
            Console.WriteLine($"Added {amount} to stock");
        }
        public void Sell(int amount)
        {
            if (amount > _stock)
            {
                Console.WriteLine("Not enough stock");
                return;
            }
            _stock -= amount;
            Console.WriteLine($"Sold {amount} items");
        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab4
{
    internal class MobilePhone
    {
        private string _brand;
        private int _batteryPercentage;

        public string Brand
        {
            get { return _brand; }
            set { _brand = value; }
        }
        public int BatteryPercentage
        {
            get { return _batteryPercentage; }
            set { _batteryPercentage = value; }
        }
        public void DecreaseBattery(int amount)
        {
            _batteryPercentage -= amount;
            Console.WriteLine($"Battery decreased by {amount}%");
        }
    }
}

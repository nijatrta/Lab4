using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab4
{
    internal class Car
    {
        private string _model;  
        private int _maxSpeed;
        public string Model
        {
            get { return _model; }
            set { _model = value; }
        }
        public int MaxSpeed
        {
            get { return _maxSpeed; }
            set { _maxSpeed = value; }
        }
        public void ShowInfo()
        {
            Console.WriteLine($"Model: {_model}, Max Speed: {_maxSpeed} km/h");
        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab4
{
    internal class StudentScore
    {
        private string _name;
        private int _score;

        public string Name
        {
            get { return _name; }
            set { _name = value; }
        }
        public int Score
        {
            get { return _score; }
            set { _score = value; }
        }
        public void ShowInfo()
        {
            Console.WriteLine($"Name: {_name}, Score: {_score}");
        }
    }
}

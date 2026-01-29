using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab4
{
    internal class Citizen
    {
        private string _finKod;
        private string _name;
        private string _surname;
        private DateTime _birthDate;

        public string FinKod
        {
            get { return _finKod; }
            set
            {
                if (value.Length != 8)
                {
                    Console.WriteLine("FinKod must be 8 characters!");
                    return;
                }
                _finKod = value.ToUpper();
            }
        }

        public string Name
        {
            get { return _name; }
            set
            {
                if (value.Length < 3 || value.Length > 25)
                {
                    Console.WriteLine("Name must be between 3 and 25 characters!");
                    return;
                }
                _name = value;
            }
        }

        public string Surname
        {
            get { return _surname; }
            set
            {
                if (value.Length < 3 || value.Length > 25)
                {
                    Console.WriteLine("Surname must be between 3 and 25 characters!");
                    return;
                }
                _surname = value;
            }
        }

        public DateTime BirthDate
        {
            get { return _birthDate; }
            set
            {
                int age = DateTime.Now.Year - value.Year;
                if (age < 18)
                {
                    Console.WriteLine("Must be at least 18 years old!");
                    return;
                }
                _birthDate = value;
            }
        }

        public void PrintCitizenInfo()
        {
            Console.WriteLine($"FinKod: {FinKod}, Name: {Name} {Surname}, Birth Date: {BirthDate.ToShortDateString()}");
        }
    }
}

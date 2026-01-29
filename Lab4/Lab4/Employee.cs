using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab4
{
    internal class Employee
    {
        public string Name { get; set; }
        public string Position { get; set; }
        private decimal _salary;

        public void ChangeSalary(decimal newSalary)
        {
           if (newSalary <= 0)
            {
                Console.WriteLine("Salary must be greater than 0 ");
                return;
            } 
           _salary = newSalary;
            Console.WriteLine($"Salary changed {_salary}");
        }
    }
}

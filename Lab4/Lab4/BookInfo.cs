using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab4
{
    internal class BookInfo
    {
        public string Title { get; set; }
        public string Author { get; set; }
        public int PageCount { get; set; }

        public void PrintInfo()
        {
            Console.WriteLine($"Book: {Title} by {Author}, Pages: {PageCount}");
        }
    }
}

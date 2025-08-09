using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab_14_list
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<string> countries = new List<string> { "Philippines", "Japan", "USA" };
            List<string> capitals = new List<string> { "Manila", "Tokyo", "Washington" };

            Console.Write("Enter country: ");
            string input = Console.ReadLine().ToLower();

            bool found = false;
            for (int i = 0; i < countries.Count; i++)
            {
                if (countries[i].ToLower() == input)
                {
                    Console.WriteLine($"Capital: {capitals[i]}");
                    found = true;
                    break;
                }
            }

            if (!found) Console.WriteLine("Country not found.");
        }
    }
}



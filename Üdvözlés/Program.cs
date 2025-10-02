using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Üdvözlés
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Név:");
            String nev = Console.ReadLine();
            Console.WriteLine($"Szervusz, {nev}!");

            Console.ReadKey();

        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TesttomegIndex
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var p1 = new Ember("Szabó Géza",2000,"férfi",175,75);
            p1.adatokKiir();


            Console.ReadKey();
        }
    }
}

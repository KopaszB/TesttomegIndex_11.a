using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TesttomegIndex
{
    internal class Ember
    {
        public Ember(string nev, int szulEv, string nem, double magassag, double suly)
        {
            Nev = nev;
            SzulEv = szulEv;
            Nem = nem;
            Magassag = magassag;
            Suly = suly;
        }

        //név, születési év, nem, magasság(cm)
        public string Nev { get; set; }
        public int SzulEv { get; set; }
        public string Nem { get; set; }
        public double Magassag { get; set; }
        public double Suly { get; set; }


        public int eletkorSzamol()
        {
            return DateTime.Now.Year - SzulEv;
        }

        public double cmAtalakit()
        {
            return Magassag / 100;
        }

        public double testtomegIndex()
        {
            return 1.3 * Suly / Math.Pow(cmAtalakit(), 2.5);
        }

        public string eredmeny()
        {
            switch (testtomegIndex())
            {
                case double x when x>0 && x<16:
                    return "Súlyos soványság";
                case double x when x >= 16 && x < 17:
                    return "Mérsékelt soványság";
                case double x when x >= 17 && x < 18.5:
                    return "Enyhe soványság";
                case double x when x >= 18.5 && x < 25:
                    return "Normál testsúly";
                case double x when x >= 25 && x < 30:
                    return "Túlsúlyos";
                case double x when x >= 30 && x < 35:
                    return "I. fokú elhízás";
                case double x when x >= 35 && x < 40:
                    return "II. fokú elhízás";
                case double x when x >= 40:
                    return "III. fokú (súlyos) elhízás";

                default:
                    return "Rossz adat!";
            }
        }

        public void adatokKiir()
        {
            Console.WriteLine($"Név: {Nev}");
            Console.WriteLine($"Születési év: {SzulEv}");
            Console.WriteLine($"Magasság(m): {cmAtalakit()}");
            Console.WriteLine($"Neme: {Nem}");
            Console.WriteLine($"Testsúly: {Suly}");
            Console.WriteLine($"Életkor: {eletkorSzamol()}");
            Console.WriteLine($"Testömeg index: {testtomegIndex():f2}");
            Console.WriteLine($"Eredmény: {eredmeny()}");
        }
    }
}

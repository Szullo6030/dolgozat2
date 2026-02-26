using System;
using System.IO;
using System.Collections.Generic;
using System.Linq;

namespace DolgozoProjekt
{
    class Dolgozo
    {
        public string Vezeteknev { get; set; }
        public string Keresztnev { get; set; }
        public string Nem { get; set; }
        public int Eletkor { get; set; }
        public int Fizetes { get; set; }
    }

    class Program
    {
        static void Main(string[] args)
        {
            List<Dolgozo> dolgozok = new List<Dolgozo>();

            // 2. feladat - Fájl beolvasása
            string[] sorok = File.ReadAllLines("adatok.txt");

            foreach (string sor in sorok)
            {
                string[] adatok = sor.Split(' ');

                Dolgozo d = new Dolgozo
                {
                    Vezeteknev = adatok[0],
                    Keresztnev = adatok[1],
                    Nem = adatok[2],
                    Eletkor = int.Parse(adatok[3]),
                    Fizetes = int.Parse(adatok[4])
                };

                dolgozok.Add(d);
            }

            // 3. feladat
            Console.WriteLine("3. feladat: Dolgozók száma: " + dolgozok.Count);

            // 4. feladat
            int osszFizetes = dolgozok
                .Where(d => d.Eletkor < 25)
                .Sum(d => d.Fizetes);


            Console.WriteLine("4. feladat: 25 év alattiak összfizetése: " + osszFizetes + " Ft");

            // 5. feladat
            Dolgozo maxFizetesu = dolgozok
                .OrderByDescending(d => d.Fizetes)
                .First();

            Console.WriteLine("5. feladat: A legnagyobb fizetésű dolgozó adatai:");
            Console.WriteLine("    A dolgozó neve: " + maxFizetesu.Vezeteknev + " " + maxFizetesu.Keresztnev);
            Console.WriteLine("    Neme: " + maxFizetesu.Nem);
            Console.WriteLine("    Életkora: " + maxFizetesu.Eletkor);
            Console.WriteLine("    Fizetése: " + maxFizetesu.Fizetes + " Ft");

            // 6. feladat
            Console.Write("6. feladat: Kérem adjon meg egy összeget: ");
            string bemenet = Console.ReadLine();

            if (int.TryParse(bemenet, out int osszeg))
            {
                bool van = dolgozok.Any(d => d.Fizetes > osszeg);

                if (van)
                {
                    Console.WriteLine("    Van olyan dolgozó, akinek a fizetése " + osszeg + " Ft felett van");
                }
                else
                {
                    Console.WriteLine("    Nincs olyan dolgozó, akinek a fizetése " + osszeg + " Ft felett van");
                }
            }
            else
            {
                Console.WriteLine("    Nem számot adott meg.");
            }

            // 7. feladat
            List<string> kiskoruak = new List<string>();

            foreach (var d in dolgozok)
            {
                if (d.Eletkor < 18)
                {
                    kiskoruak.Add($"{d.Vezeteknev} {d.Keresztnev} {d.Nem} {d.Eletkor} {d.Fizetes}");
                }
            }

            File.WriteAllLines("diakok.txt", kiskoruak);

            Console.WriteLine("7. feladat: A kiskorú dolgozók kiírása a diakok.txt fájlba megtörtént.");
        }
    }
}
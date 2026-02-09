using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace csapat__bmi_valami_
{
    internal class Program
    {
        static void Main(string[] args)
        {


            List<sportolok> sportoloks = new List<sportolok>();
            var sorok = File.ReadAllLines("C:\\Users\\takacsk\\source\\repos\\csapat (bmi valami)\\csapat (bmi valami)\\adatok.txt");


            foreach (var sor in sorok.Skip(1))
            {
                var adatok = sor.Split(',');
                sportolok sportolo = new sportolok();
                sportolo.Nev = adatok[0];
                sportolo.Sportag = adatok[1];
                sportolo.Rang = adatok[2];
                sportolo.Esemenyek = int.Parse(adatok[3]);
                sportolo.Gyozelmek = int.Parse(adatok[4]);
                sportolo.Dobogoshelyezes = int.Parse(adatok[5]);
                sportolo.Top10 = int.Parse(adatok[6]);
                sportolo.Kozossegkovetok = int.Parse(adatok[7]);
                sportoloks.Add(sportolo);
            }
            //for (int i = 0; i < sportoloks.Count; i++)
            {
                foreach (var sportolo in sportoloks)
                {

                    Console.WriteLine(sportolo);
                    Console.WriteLine();
                }
                Console.WriteLine();
                Console.WriteLine($"Sportolók száma: {sportoloks.Count}");

            }                     

            


            sportolok maximum = sportoloks[0];
            for (int i = 0; i < sportoloks.Count; i++)
            {
                if (sportoloks[i].Esemenyek + sportoloks[i].Gyozelmek + sportoloks[i].Dobogoshelyezes + sportoloks[i].Top10 
                    + sportoloks[i].Kozossegkovetok > maximum.Esemenyek + maximum.Gyozelmek
                    + maximum.Dobogoshelyezes + maximum.Top10 + maximum.Kozossegkovetok)
                {
                    maximum = sportoloks[i];
                }

            }
            Console.WriteLine(  );
            Console.WriteLine("A legjobb sportoló: " +  $"{maximum}");
            Console.WriteLine(  );
        }
    }
}

   
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace csapat__bmi_valami_
{
    internal class sportolok
    {
        public sportolok() { }

        public string Nev { get; set; }
        public string Sportag { get; set; }
        public string Rang { get; set; }
        public int Esemenyek { get; set; }
        public int Gyozelmek { get; set; }
        public int Dobogoshelyezes { get; set; }
        public int Top10 { get; set; }
        public int Kozossegkovetok { get; set; } = -1;

        public sportolok(string nev, string sportag, string rang, int esemenyek,
                         int gyozelmek, int dobogoshelyezes, int top10, int kozossegkovetok)
        {
            Nev = nev;
            Sportag = sportag;
            Rang = rang;
            Esemenyek = esemenyek;
            Gyozelmek = gyozelmek;
            Dobogoshelyezes = dobogoshelyezes;
            Top10 = top10;
            Kozossegkovetok = kozossegkovetok;
        }

        public override string ToString()
        {
            return $"Név: {Nev}\n" +
                   $"Sportág: {Sportag}\n" +
                   $"Rang: {Rang}\n" +
                   $"Események: {Esemenyek}\n" +
                   $"Győzelmek: {Gyozelmek}\n" +
                   $"Dobogós helyezések: {Dobogoshelyezes}\n" +
                   $"Top10: {Top10}\n" +
                   $"Közösségkövetők: " + ((Kozossegkovetok == -1) ? "Nem publikus" : Kozossegkovetok);
          
        }

        
        public double GyozelmiArany()
        {
            if (Esemenyek == 0) return 0;
            return (double)Gyozelmek / Esemenyek;
        }

        public void Osszehasonlit(sportolok masik)
        {
            Console.WriteLine($"Összehasonlítás: {Nev} vs {masik.Nev}\n");

            Hasonlit("Események", Esemenyek, masik.Esemenyek, masik);
            Hasonlit("Győzelmek", Gyozelmek, masik.Gyozelmek, masik);
            Hasonlit("Dobogós helyezések", Dobogoshelyezes, masik.Dobogoshelyezes, masik);
            Hasonlit("Top10", Top10, masik.Top10, masik);
            Hasonlit("Követők", Kozossegkovetok, masik.Kozossegkovetok, masik);
        }

        private void Hasonlit(string megnevezes, int a, int b, sportolok masik)
        {
            if (a > b)
                Console.WriteLine($"{megnevezes}: {Nev} a jobb ({a} > {b})");
            else if (b > a)
                Console.WriteLine($"{megnevezes}: {masik.Nev} a jobb ({b} > {a})");
            else
                Console.WriteLine($"{megnevezes}: döntetlen ({a})");
        }
    }
}

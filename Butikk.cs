using System;
using System.Collections.Generic;
using System.Text;

namespace CodeAlongC_
{
    internal class Butikk
    {
        public List<Vare> varer = new List<Vare>
        {
            new Vare("Melk", 50),
            new Vare("Egg", 40),
            new Vare("Sukker", 200),
        };

        public void ShowInv()
        {
            for (int i = 0; i < varer.Count; i++)
            {
                Console.WriteLine($"{i} > Name: {varer[i].Products} | Price: {varer[i].Price}");
            }
        }
    }
}

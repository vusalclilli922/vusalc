using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        Console.Write("Cümləni daxil edin: ");
        string cumle = Console.ReadLine();

        // Sözləri ayırmaq (boşluq və durğu işarələrinə görə)
        char[] ayraclar = { ' ', ',', '.', '!', '?', ';', ':' };
        string[] sozler = cumle.Split(ayraclar, StringSplitOptions.RemoveEmptyEntries);

        Dictionary<string, int> sozSaylari = new Dictionary<string, int>();

        foreach (string soz in sozler)
        {
            string temizSoz = soz.ToLower(); // Böyük/kiçik hərf fərqini aradan qaldırmaq

            if (sozSaylari.ContainsKey(temizSoz))
                sozSaylari[temizSoz]++;
            else
                sozSaylari[temizSoz] = 1;
        }

        Console.WriteLine("\nSözlərin təkrar sayı:");
        foreach (var item in sozSaylari)
        {
            Console.WriteLine($"{item.Key} : {item.Value}");
        }
    }
}
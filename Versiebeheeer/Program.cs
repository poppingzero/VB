using System.Xml.Serialization;

namespace Versiebeheeer;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("=== Kassa ===");

        Console.Write("Productnaam: ");
        string product = Console.ReadLine() ?? "";

        Console.Write("Prijs per stuk: ");
        decimal prijs = decimal.Parse(Console.ReadLine() ?? "");

        Console.Write("Aantal: ");
        int aantal = int.Parse(Console.ReadLine() ?? "");

        decimal vermenigvulden = prijs * aantal;
        decimal korting = 0;

        if (vermenigvulden >= 100)
        {
            korting = vermenigvulden * 0.10m;
        }
        else if (vermenigvulden >= 50)
        {
            korting = vermenigvulden * 0.05m;
        }

        decimal subtotaal = vermenigvulden - korting;
        decimal btw = subtotaal * 0.21m;
        decimal tebetalen = subtotaal + btw;

        Console.WriteLine();
        Console.WriteLine("==========================");
        Console.WriteLine("         KASSABON");
        Console.WriteLine("==========================");
        Console.WriteLine("Product: " + product);
        Console.WriteLine("Prijs per stuk: " + prijs.ToString("C"));
        Console.WriteLine("Aantal: " + aantal);
        Console.WriteLine("Subtotaal: " + subtotaal.ToString("C"));
        Console.WriteLine("Korting: " + korting.ToString("C"));
        Console.WriteLine("BTW: " + btw.ToString("C"));
        Console.WriteLine("--------------------------");
        Console.WriteLine("Te betalen: " + tebetalen.ToString("C"));
        Console.WriteLine("==========================");
    }
}
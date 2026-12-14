namespace versiebeheer_refactoring;

class Program
{
    static void Main(string[] args)
    {

        Console.WriteLine("=== Kassa ===");

        Console.Write("Productnaam: ");
        string product = Console.ReadLine() ?? "";

        Console.Write("Prijs per stuk: ");
        decimal prijs_per_stuk = decimal.Parse(Console.ReadLine() ?? "");

        Console.Write("Aantal: ");
        int aantal_producten = int.Parse(Console.ReadLine() ?? "");

        decimal prijs_zonder_btw = prijs_per_stuk * aantal_producten;
        decimal korting = 0;

        if (prijs_zonder_btw >= 100)
        {
            korting = prijs_zonder_btw * 0.10m;
        }
        else if (prijs_zonder_btw >= 50)
        {
            korting = prijs_zonder_btw * 0.05m;
        }

        decimal prijs_inclusief_korting = prijs_zonder_btw - korting;
        decimal btw = prijs_inclusief_korting * 0.21m;
        decimal totaal_bedrag = prijs_inclusief_korting + btw;

        Console.WriteLine();
        Console.WriteLine("==========================");
        Console.WriteLine("         KASSABON");
        Console.WriteLine("==========================");
        Console.WriteLine("Product: " + product);
        Console.WriteLine("Prijs per stuk: " + prijs_per_stuk.ToString("C"));
        Console.WriteLine("Aantal: " + aantal_producten);
        Console.WriteLine("Subtotaal: " + prijs_zonder_btw.ToString("C"));
        Console.WriteLine("Korting: " + korting.ToString("C"));
        Console.WriteLine("BTW: " + btw.ToString("C"));
        Console.WriteLine("--------------------------");
        Console.WriteLine("Te betalen: " + totaal_bedrag.ToString("C"));
        Console.WriteLine("==========================");
        
    }
}
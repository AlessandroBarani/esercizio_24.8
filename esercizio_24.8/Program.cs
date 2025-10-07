class Program
{
    static void Main(string[] args)
    {
        NomeAmico amico = new NomeAmico("Alessandro", "Barani", "Via Roma 5", "alessandro@email.com", "3331112222", StatoCivile.NonSposato);
        string testo = amico.ToString();
        Console.WriteLine("Amico serializzato:\n" + testo);
        NomeAmico parsedAmico = NomeAmico.Parse(testo);
        Console.WriteLine("\nAmico ricostruito con Parse():");
        Console.WriteLine(parsedAmico.ToString());
        Console.WriteLine("\nVerifica uguale: " + (amico.ToString() == parsedAmico.ToString() ? "Sì" : "No"));
    }
}

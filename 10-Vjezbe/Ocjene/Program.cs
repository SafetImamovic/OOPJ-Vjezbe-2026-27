// Vježba 10 - Zadatak: učitavanje ocjena i vlastiti izuzetak (knjiga, zadatak 7.5)

string[][] testovi =
[
    ["Ajna;9", "Haris;7", "Emina;10"],
    ["Ajna;9", "Haris;sedam"],
    ["Ajna;9", "Haris;7", "Emina;11"],
    ["Ajna;9", "Haris"],
];

foreach (string[] linije in testovi)
{
    try
    {
        var ocjene = UcitajOcjene(linije);
        Console.WriteLine($"OK: {string.Join(", ", ocjene.Select(o => $"{o.Ime} {o.Ocjena}"))}");
    }
    catch (NevazecaOcjenaException ex)
    {
        Console.WriteLine($"Greška u liniji {ex.Linija} ('{ex.Tekst}'): {ex.Message}");
        if (ex.InnerException is not null)
            Console.WriteLine($"  uzrok: {ex.InnerException.GetType().Name}");
    }
}

static List<(string Ime, int Ocjena)> UcitajOcjene(string[] linije)
{
    var rezultat = new List<(string Ime, int Ocjena)>();

    for (int i = 0; i < linije.Length; i++)
    {
        int brojLinije = i + 1;
        string[] dijelovi = linije[i].Split(';');
        if (dijelovi.Length != 2)
            throw new NevazecaOcjenaException("Linija mora biti oblika 'Ime;ocjena'.", brojLinije, linije[i]);

        int ocjena;
        try
        {
            ocjena = int.Parse(dijelovi[1]);
        }
        catch (FormatException fe)
        {
            throw new NevazecaOcjenaException("Ocjena nije broj.", brojLinije, linije[i], fe);
        }

        if (ocjena is < 5 or > 10)
            throw new NevazecaOcjenaException("Ocjena mora biti između 5 i 10.", brojLinije, linije[i]);

        rezultat.Add((dijelovi[0], ocjena));
    }

    return rezultat;
}

class NevazecaOcjenaException : Exception
{
    public NevazecaOcjenaException() { }
    public NevazecaOcjenaException(string poruka) : base(poruka) { }
    public NevazecaOcjenaException(string poruka, Exception unutrasnji) : base(poruka, unutrasnji) { }

    public NevazecaOcjenaException(string poruka, int linija, string tekst, Exception? unutrasnji = null)
        : base(poruka, unutrasnji)
    {
        Linija = linija;
        Tekst = tekst;
    }

    public int Linija { get; }
    public string Tekst { get; } = "";
}

// Vježba 10 - Izuzeci (knjiga, odjeljak 7.7)

// 1. try - catch - finally
Console.WriteLine("== 1. try-catch-finally ==");
string?[] ulazi = ["42", "četrdeset", "99999999999", null];
foreach (string? ulaz in ulazi)
{
    ParsirajIIspisi(ulaz);
}

// 2. Dva prolaza CLR-a: filter (when) se izvrši prije unutrašnjeg finally
Console.WriteLine("\n== 2. Dva prolaza ==");
try
{
    Nivo1();
}
catch (Exception ex) when (Zabiljezi(ex))
{
    Console.WriteLine("4. catch u glavnom programu");
}

// 3. Filteri izuzetaka
Console.WriteLine("\n== 3. Filteri when ==");
foreach (int kod in new[] { 404, 500, 503 })
{
    try
    {
        throw new ServisException(kod);
    }
    catch (ServisException ex) when (ex.Kod == 404)
    {
        Console.WriteLine($"{ex.Kod}: resurs ne postoji");
    }
    catch (ServisException ex) when (ex.Kod >= 500)
    {
        Console.WriteLine($"{ex.Kod}: greška servera, pokušaj ponovo");
    }
}

// 4. Vlastiti izuzetak i provjera argumenata
Console.WriteLine("\n== 4. Vlastiti izuzetak ==");
var racun = new BankovniRacun("1340-0000-1234", stanje: 120m);
try
{
    racun.Isplati(50m);
    racun.Isplati(200m);
}
catch (NedovoljnoSredstavaException ex)
{
    Console.WriteLine(ex.Message);
    Console.WriteLine($"Nedostaje: {ex.Nedostaje:N2} KM");
}

try
{
    racun.Isplati(-5m);
}
catch (ArgumentOutOfRangeException ex)
{
    Console.WriteLine($"{ex.GetType().Name}: parametar '{ex.ParamName}'");
}

// 5. Omotavanje: novi izuzetak, original kao InnerException
Console.WriteLine("\n== 5. InnerException ==");
try
{
    UcitajIznos("12,5 KM");
}
catch (InvalidOperationException ex)
{
    Console.WriteLine($"Message:        {ex.Message}");
    Console.WriteLine($"InnerException: {ex.InnerException?.GetType().Name}");
}

// 6. throw; naspram throw ex;
Console.WriteLine("\n== 6. throw; i throw ex; ==");
try { Obrada.Pokreni(sacuvajTrag: true); }
catch (Exception ex) { IspisiTrag("throw;   ", ex); }

try { Obrada.Pokreni(sacuvajTrag: false); }
catch (Exception ex) { IspisiTrag("throw ex;", ex); }

// 7. finally i using
Console.WriteLine("\n== 7. finally i using ==");
Console.WriteLine($"Vraćeno: {Vrati()}");
try
{
    using var dnevnik = new Resurs("dnevnik");
    using var datoteka = new Resurs("datoteka");
    throw new InvalidOperationException("prekid obrade");
}
catch (InvalidOperationException ex)
{
    Console.WriteLine($"Uhvaćeno: {ex.Message}");
}

// 8. TryParse: očekivan neuspjeh bez izuzetka
Console.WriteLine("\n== 8. TryParse ==");
foreach (string unos in new[] { "123", "12a" })
{
    if (int.TryParse(unos, out int broj))
        Console.WriteLine($"'{unos}' -> {broj}");
    else
        Console.WriteLine($"'{unos}' nije broj (bez izuzetka)");
}

static void ParsirajIIspisi(string? ulaz)
{
    try
    {
        int broj = int.Parse(ulaz!);
        Console.WriteLine($"Unijeli ste broj: {broj}");
    }
    catch (FormatException)
    {
        Console.WriteLine($"'{ulaz}' nije validan cijeli broj.");
    }
    catch (OverflowException)
    {
        Console.WriteLine($"'{ulaz}' je izvan opsega tipa int.");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Nepredviđeno: {ex.GetType().Name}");
    }
    finally
    {
        Console.WriteLine("  (finally: obrada završena)");
    }
}

static bool Zabiljezi(Exception ex)
{
    Console.WriteLine($"2. filter ispituje {ex.GetType().Name}");
    return true;
}

static void Nivo1()
{
    try
    {
        Nivo2();
    }
    finally
    {
        Console.WriteLine("3. finally u Nivo1");
    }
}

static void Nivo2()
{
    Console.WriteLine("1. Nivo2 baca izuzetak");
    throw new InvalidOperationException("Greška u Nivo2");
}

static decimal UcitajIznos(string tekst)
{
    try
    {
        return decimal.Parse(tekst);
    }
    catch (FormatException fe)
    {
        throw new InvalidOperationException("Iznos se ne može učitati.", fe);
    }
}

static void IspisiTrag(string naslov, Exception ex)
{
    var metode = ex.StackTrace!.Split('\n')
        .Select(l => l.Trim())
        .Where(l => l.StartsWith("at "))
        .Select(l => l[3..l.IndexOf('(')]);
    Console.WriteLine($"{naslov} {string.Join(" <- ", metode)}");
}

static int Vrati()
{
    int x = 1;
    try
    {
        return x;                  // vrijednost 1 je već izračunata
    }
    finally
    {
        x = 99;                    // ne mijenja vraćenu vrijednost
        Console.WriteLine("finally prije povratka");
    }
}

class ServisException(int kod) : Exception($"Servis je vratio {kod}")
{
    public int Kod { get; } = kod;
}

class BankovniRacun(string broj, decimal stanje)
{
    public string Broj { get; } = broj;
    public decimal Stanje { get; private set; } = stanje;

    public void Isplati(decimal iznos)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(iznos);   // greška pozivaoca
        if (iznos > Stanje)
        {
            throw new NedovoljnoSredstavaException(iznos, Stanje);  // greška domena
        }
        Stanje -= iznos;
        Console.WriteLine($"Isplata {iznos:N2}, stanje {Stanje:N2}");
    }
}

class NedovoljnoSredstavaException : Exception
{
    public NedovoljnoSredstavaException() { }
    public NedovoljnoSredstavaException(string poruka) : base(poruka) { }
    public NedovoljnoSredstavaException(string poruka, Exception unutrasnji)
        : base(poruka, unutrasnji) { }

    public NedovoljnoSredstavaException(decimal trazeno, decimal stanje)
        : base($"Traženo {trazeno:N2} KM, a stanje je {stanje:N2}.")
    {
        Trazeno = trazeno;
        Raspolozivo = stanje;
    }

    public decimal Trazeno { get; }
    public decimal Raspolozivo { get; }
    public decimal Nedostaje => Trazeno - Raspolozivo;
}

static class Obrada
{
    public static void Pokreni(bool sacuvajTrag)
    {
        try
        {
            Nivo2();
        }
        catch (InvalidOperationException ex)
        {
#pragma warning disable CA2200 // namjerno, za poređenje
            if (sacuvajTrag) throw;
            else throw ex;
#pragma warning restore CA2200
        }
    }

    static void Nivo2() => Nivo3();
    static void Nivo3() => throw new InvalidOperationException("x");
}

class Resurs : IDisposable
{
    private readonly string _ime;

    public Resurs(string ime)
    {
        _ime = ime;
        Console.WriteLine($"Otvoren: {_ime}");
    }

    public void Dispose() => Console.WriteLine($"Zatvoren: {_ime}");
}

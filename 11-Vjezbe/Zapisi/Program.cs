// Vježba 11 - Zapisi (knjiga, odjeljak 8.6, str. 343-351)

// 1. Pozicijski zapis: jedna linija daje konstruktor, svojstva, Equals, ToString, Deconstruct
var s1 = new Student("Ajna", "Hodžić", "PF-1234");
var s2 = new Student("Ajna", "Hodžić", "PF-1234");

Console.WriteLine(s1);                        // Student { Ime = Ajna, ... }
Console.WriteLine(s1 == s2);                  // True: porede se vrijednosti
Console.WriteLine(ReferenceEquals(s1, s2));   // False: to su dva objekta

var (ime, _, indeks) = s1;
Console.WriteLine($"{ime}, {indeks}");

// s1.Prezime = "Begić";   // greška CS8852: svojstvo je init

// 2. Klasa za poređenje: bez redefinisanog Equals poredi reference
var k1 = new StudentKlasa("Ajna");
var k2 = new StudentKlasa("Ajna");
Console.WriteLine($"Klasa: {k1 == k2}, zapis: {s1 == s2}");

// 3. Izraz with: nova kopija, original ostaje netaknut
var starija = s1 with { Indeks = "PF-9999" };
Console.WriteLine(starija);
Console.WriteLine(s1 == starija);             // False

// 4. Zamka: with pravi PLITKU kopiju
var ajna = new Dosije("Ajna", [8, 9]);
var kopija = ajna with { };
kopija.Ocjene.Add(10);                        // mijenja i original!
Console.WriteLine(string.Join(", ", ajna.Ocjene));

var nezavisna = ajna with { Ocjene = [.. ajna.Ocjene] };
nezavisna.Ocjene.Add(6);
Console.WriteLine($"{ajna.Ocjene.Count} {nezavisna.Ocjene.Count}");

// 5. Zapis sa tijelom: izračunato svojstvo, metoda i validacija
var ispit = new Ispit("OOP", 87);
Console.WriteLine(ispit);
Console.WriteLine($"Položen: {ispit.JePolozen()}");

try
{
    var los = ispit with { Bodovi = 120 };
}
catch (ArgumentOutOfRangeException e)
{
    Console.WriteLine($"Greška: {e.ParamName} = {e.ActualValue}");
}

// 6. record struct: vrijednosni tip
var cijena = new Iznos(12.50m, "KM");
var popust = cijena with { Vrijednost = 10m };
Console.WriteLine($"{cijena} -> {popust}");

// 7. Nasljeđivanje zapisa: jednakost uzima u obzir i stvarni tip
Osoba osoba = new("Ajna", "Hodžić");
Osoba student = new Upisani("Ajna", "Hodžić", "PF-1234");
Console.WriteLine(osoba == student);          // False: različit tip
Console.WriteLine(student);

public record Student(string Ime, string Prezime, string Indeks);

public class StudentKlasa(string ime)
{
    public string Ime { get; } = ime;
}

public record Dosije(string Ime, List<int> Ocjene);

public record Ispit(string Predmet, int Bodovi)
{
    public int Bodovi
    {
        get;
        init => field = Provjeri(value);      // za with i inicijalizator
    } = Provjeri(Bodovi);                     // za konstruktor

    public int Ocjena => Bodovi switch
    {
        >= 95 => 10,
        >= 85 => 9,
        >= 75 => 8,
        >= 65 => 7,
        >= 55 => 6,
        _ => 5,
    };

    public bool JePolozen() => Ocjena > 5;

    /// <summary>Vraća bodove ako su u opsegu 0-100.</summary>
    /// <exception cref="ArgumentOutOfRangeException">Bodovi su izvan opsega 0-100.</exception>
    private static int Provjeri(int b) =>
        b is >= 0 and <= 100
            ? b
            : throw new ArgumentOutOfRangeException(nameof(Bodovi), b, "Bodovi moraju biti 0-100.");
}

public readonly record struct Iznos(decimal Vrijednost, string Valuta);

public record Osoba(string Ime, string Prezime);

public record Upisani(string Ime, string Prezime, string Indeks) : Osoba(Ime, Prezime);

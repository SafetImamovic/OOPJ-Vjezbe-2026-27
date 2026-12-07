using NullableDemo;

// 1. Osnove: int? i HasValue / Value
Int32? kolicina = 3;
int rezultat = (int)kolicina;
Nullable<int> kolicina_wrapper = null;
Console.WriteLine($"HasValue: {kolicina.HasValue}");
// Console.WriteLine(kolicina.Value);   // InvalidOperationException

FileStream? file = null;

kolicina = 42;
Console.WriteLine($"HasValue: {kolicina.HasValue}, Value: {kolicina.Value}");

// 2. Operatori ?? i ??=
int? nepoznato = null;
int sigurno = nepoznato ?? 0;
Console.WriteLine($"?? : {sigurno}");
nepoznato ??= 10;
Console.WriteLine($"??= : {nepoznato}");

// 3. Podignuti operatori (lifted): sa null poredenje daje false, aritmetika daje null
int? x = 5;
int? y = null;
Console.WriteLine($"x == y: {x == y}");
Console.WriteLine($"x < 6:  {x < 6}");
Console.WriteLine($"y < 6:  {y < 6}");
Console.WriteLine($"y > 6:  {y > 6}");
Console.WriteLine($"y != 5: {y != 5}");
Console.WriteLine($"x + y:  {(x + y)?.ToString() ?? "null"}");

// 4. Unos sa tastature: prazan Enter znaci "nepoznato"
Console.Write("Unesite kolicinu (Enter ako nije poznata): ");
string? unos = Console.ReadLine();
int? unesena = int.TryParse(unos, out int broj) ? broj : null;
Console.WriteLine(unesena is null ? "Kolicina nije poznata." : $"Kolicina: {unesena}");

// 5. Zadatak: Knjiga i Knjizara
var knjige = new List<Knjiga>
{
        new() { Naziv = "Diskretna matematika", BrojKopija = null, DatumPublikacije = null },
        new() { Naziv = "OOPJ", BrojKopija = 10, DatumPublikacije = DateTime.Today.AddDays(10) },
        new() { Naziv = "Algoritmi", BrojKopija = 4 },
        new() { Naziv = "Baze podataka" },
};

var knjizara = new Knjizara();
foreach (var k in knjige)
{
        knjizara.PrikaziInfoKnjige(k);
        Console.WriteLine();
}

// 6. Dodatak: nullable i LINQ
var najvise = knjige.MaxBy(k => k.BrojKopija);
Console.WriteLine($"Najvise kopija: {najvise?.Naziv}");

double? prosjek = knjige.Average(k => k.BrojKopija);   // null se preskace
Console.WriteLine($"Prosjek (preskace null): {prosjek}");

var bezKopija = knjige.Where(k => !k.BrojKopija.HasValue).Select(k => k.Naziv);
Console.WriteLine($"Bez podataka o kopijama: {string.Join(", ", bezKopija)}");

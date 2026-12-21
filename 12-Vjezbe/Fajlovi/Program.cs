// Vježba 12 - Zadatak za samostalni rad: asinhrono čitanje fajlova i LINQ (knjiga, zadatak 11.7)

string folder = Path.Combine(Path.GetTempPath(), "oopj-vjezba-12");
Directory.CreateDirectory(folder);

Dictionary<string, string> sadrzaji = new()
{
    ["oop.txt"] = "Klasa opisuje objekat. Objekat je instanca klase, a klasa je nacrt.",
    ["linq.txt"] = "LINQ upit je odložen: upit se izvršava tek kad ga obilazimo, a ne kad ga napišemo.",
    ["async.txt"] = "Await ne blokira nit. Dok zadatak čeka, nit je slobodna.",
};

// 1. Pisanje: sva tri fajla uporedo
await Task.WhenAll(sadrzaji.Select(s => File.WriteAllTextAsync(Path.Combine(folder, s.Key), s.Value)));

try
{
    // 2. Čitanje: sva tri fajla uporedo, rezultat dolazi istim redoslijedom kao zadaci
    string[] putanje = [.. sadrzaji.Keys.Select(ime => Path.Combine(folder, ime))];
    string[] tekstovi = await Task.WhenAll(putanje.Select(p => File.ReadAllTextAsync(p)));

    // 3. Obrada LINQ-om
    var fajlovi = putanje.Zip(tekstovi, (putanja, tekst) => (Ime: Path.GetFileName(putanja), Rijeci: Rijeci(tekst)))
        .ToList();   // obilazimo dva puta, pa riječi računamo samo jednom

    foreach (var (ime, rijeci) in fajlovi)
    {
        Console.WriteLine($"{ime,-10} {rijeci.Length,2} riječi");
    }

    var najcesce = fajlovi
        .SelectMany(f => f.Rijeci)
        .CountBy(r => r)
        .Where(p => p.Value > 1)
        .OrderByDescending(p => p.Value)
        .ThenBy(p => p.Key);

    Console.WriteLine($"\nRiječi koje se ponavljaju: {string.Join(", ", najcesce.Select(p => $"{p.Key} ({p.Value})"))}");
}
finally
{
    // 4. Brisanje i kad nešto pukne
    Directory.Delete(folder, recursive: true);
    Console.WriteLine($"\nObrisan folder {Path.GetFileName(folder)}");
}

static string[] Rijeci(string tekst) =>
    tekst.Split([' ', '.', ',', ':'], StringSplitOptions.RemoveEmptyEntries)
         .Select(r => r.ToLowerInvariant())
         .ToArray();

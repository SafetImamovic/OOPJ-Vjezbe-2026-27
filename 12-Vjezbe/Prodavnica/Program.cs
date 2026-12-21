// Vježba 12 - Zadatak: narudžbe u prodavnici (LINQ)

Narudzba[] narudzbe =
[
    new("Ajna", "Laptop", "Računari", 1, 1450.00m),
    new("Tarik", "Miš", "Oprema", 2, 25.50m),
    new("Ajna", "Monitor", "Računari", 2, 320.00m),
    new("Lejla", "Tastatura", "Oprema", 1, 60.00m),
    new("Emir", "Miš", "Oprema", 1, 25.50m),
    new("Tarik", "Laptop", "Računari", 1, 1450.00m),
    new("Lejla", "Slušalice", "Audio", 3, 80.00m),
    new("Emir", "Zvučnik", "Audio", 1, 150.00m),
    new("Ajna", "Miš", "Oprema", 1, 25.50m),
];

// 1. Prihod po kategoriji, od najveće
Console.WriteLine("Prihod po kategoriji:");
var poKategoriji = narudzbe
    .GroupBy(n => n.Kategorija)
    .Select(g => (Kategorija: g.Key, Prihod: g.Sum(n => n.Iznos)))
    .OrderByDescending(k => k.Prihod);
foreach (var (kategorija, prihod) in poKategoriji)
{
    Console.WriteLine($"  {kategorija,-9} {prihod,9:F2} KM");
}

// 2. Kupac koji je najviše potrošio
var najboljiKupac = narudzbe
    .GroupBy(n => n.Kupac)
    .Select(g => (Kupac: g.Key, Ukupno: g.Sum(n => n.Iznos)))
    .MaxBy(k => k.Ukupno);
Console.WriteLine($"\nNajbolji kupac: {najboljiKupac.Kupac} ({najboljiKupac.Ukupno:F2} KM)");

// 3. Proizvodi koje je naručilo više od jednog kupca, abecedno
var popularni = narudzbe
    .GroupBy(n => n.Proizvod)
    .Where(g => g.Select(n => n.Kupac).Distinct().Count() > 1)
    .Select(g => g.Key)
    .Order();
Console.WriteLine($"Naručilo više kupaca: {string.Join(", ", popularni)}");

// 4. Kratka statistika
Console.WriteLine($"Prosječan iznos narudžbe: {narudzbe.Average(n => n.Iznos):F2} KM");
Console.WriteLine($"Ima li narudžbi iznad 1000 KM: {narudzbe.Any(n => n.Iznos > 1000)}");
Console.WriteLine($"Prva narudžba iz kategorije Audio: {narudzbe.First(n => n.Kategorija == "Audio").Proizvod}");

record Narudzba(string Kupac, string Proizvod, string Kategorija, int Kolicina, decimal Cijena)
{
    public decimal Iznos => Kolicina * Cijena;
}

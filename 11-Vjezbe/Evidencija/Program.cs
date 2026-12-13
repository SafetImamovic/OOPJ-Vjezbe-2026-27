// Vježba 11 - Zadatak: evidencija ispita (zapisi, obrasci, n-torke i kolekcije zajedno)

string[] linije =
[
    "Ajna;OOP;87",
    "Tarik;OOP;48",
    "Ajna;Matematika;71",
    "Lejla;OOP;96",
    "Tarik;Matematika;66",
    "Ajna;OOP;87",          // duplikat
    "Lejla;Matematika;52",
    "Emir;OOP",             // neispravna linija
    "Emir;OOP;sto",         // neispravna linija
];

// 1. Učitavanje: obrazac liste + TryParse, duplikati preko HashSet<Prijava>
HashSet<Prijava> prijave = [];
foreach (string linija in linije)
{
    if (linija.Split(';') is [var ime, var predmet, var tekst] && int.TryParse(tekst, out int bodovi))
    {
        if (!prijave.Add(new Prijava(ime, predmet, bodovi)))
            Console.WriteLine($"Duplikat: {linija}");
    }
    else
    {
        Console.WriteLine($"Preskočena linija: {linija}");
    }
}

// 2. Grupisanje po studentu: Dictionary<string, List<Prijava>>
var poStudentu = new Dictionary<string, List<Prijava>>();
foreach (Prijava p in prijave)
{
    if (!poStudentu.TryGetValue(p.Student, out List<Prijava>? lista))
    {
        lista = [];
        poStudentu[p.Student] = lista;
    }
    lista.Add(p);
}

// 3. Statistika po studentu kao n-torka
Console.WriteLine();
foreach (var (student, lista) in poStudentu)
{
    var (prosjek, polozeno) = Statistika(lista);
    Console.WriteLine($"{student,-6} prosjek ocjena {prosjek:F2}, položeno {polozeno}/{lista.Count}");
}

// 4. Ko je položio oba predmeta: presjek dva skupa
HashSet<string> polozioOop = [];
HashSet<string> polozioMat = [];
foreach (Prijava p in prijave)
{
    if (p is { Predmet: "OOP", Ocjena: > 5 }) polozioOop.Add(p.Student);
    if (p is { Predmet: "Matematika", Ocjena: > 5 }) polozioMat.Add(p.Student);
}
polozioOop.IntersectWith(polozioMat);
Console.WriteLine($"\nPoložili oba predmeta: {string.Join(", ", polozioOop)}");

static (double Prosjek, int Polozeno) Statistika(List<Prijava> prijave)
{
    int zbir = 0, polozeno = 0;
    foreach (Prijava p in prijave)
    {
        zbir += p.Ocjena;
        if (p.Ocjena > 5) polozeno++;
    }
    return ((double)zbir / prijave.Count, polozeno);
}

record Prijava(string Student, string Predmet, int Bodovi)
{
    public int Ocjena => Bodovi switch
    {
        >= 95 => 10,
        >= 85 => 9,
        >= 75 => 8,
        >= 65 => 7,
        >= 55 => 6,
        _ => 5,
    };
}

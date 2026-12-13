// Vježba 11 - Prepoznavanje obrazaca (knjiga, odjeljak 8.7, str. 351-361)

// 1. Obrasci tipa, deklaracije i konstante
object?[] vrijednosti = [42, "Zenica", "ok", 3.14, new Student("Ajna", null, 9.1), null, 'x'];
foreach (object? v in vrijednosti)
{
    Console.WriteLine(Opisi(v));
}

// 2. Relacijski i logički obrasci
foreach (int b in new[] { 97, 86, 55, 30 })
{
    Console.WriteLine($"{b} bodova -> ocjena {Ocjena(b)}");
}

int x = 6;
Console.WriteLine(x is not (5 or 6));   // False: nije ni 5 ni 6
Console.WriteLine(x is not 5 or 6);     // True: (not 5) or 6 - namjerno, kompajler javlja CS9336
Console.WriteLine(JeVikend(DayOfWeek.Sunday));

// 3. Obrasci svojstva
Student[] studenti =
[
    new("Ajna", new Adresa("Zenica", "72000"), 9.1),
    new("Tarik", new Adresa("Kakanj", "72240"), 7.8),
    new("Emina", null, 8.4),
];

foreach (Student s in studenti)
{
    string izZenice = s is { Adresa.Grad: "Zenica" } ? "da" : "ne";
    string dom = s is { Adresa.Grad: not "Zenica", Prosjek: >= 7.5 } ? "pravo na dom" : "-";
    Console.WriteLine($"{s.Ime,-6} iz Zenice: {izZenice}, {dom}");
}

// 4. Pozicijski obrazac nad zapisom i n-torkom
Console.WriteLine(Kvadrant(new Tacka(-3, 4)));
Console.WriteLine(Kvadrant(new Tacka(0, 7)));
Console.WriteLine(Status(9, true));
Console.WriteLine(Status(5, true));
Console.WriteLine(Status(5, false));

// 5. Obrasci liste
string[][] komande =
[
    ["upisi", "Ajna", "Hodžić"],
    ["ocjena", "PF-1234", "9"],
    ["ocjena", "PF-1234", "11"],
    ["pomoc", "sve", "komande"],
    [],
];
foreach (string[] k in komande)
{
    Console.WriteLine(Izvrsi(k));
}

static string Opisi(object? o) => o switch
{
    null => "null",
    int broj => $"cijeli broj {broj}",                 // deklaracija
    string { Length: > 3 } s => $"dugačak string {s}", // tip + svojstvo
    string s => $"kratak string {s}",
    double => "neki double",                           // samo tip
    Student st => $"student {st.Ime}",
    _ => $"nešto drugo ({o.GetType().Name})",
};

/// <summary>Pretvara bodove (0-100) u ocjenu od 5 do 10.</summary>
/// <exception cref="ArgumentOutOfRangeException">Bodovi su izvan opsega 0-100.</exception>
static int Ocjena(int bodovi) => bodovi switch
{
    > 100 or < 0 => throw new ArgumentOutOfRangeException(nameof(bodovi)),
    >= 95 => 10,
    >= 85 => 9,
    >= 75 => 8,
    >= 65 => 7,
    >= 55 => 6,
    _ => 5,
};

static bool JeVikend(DayOfWeek d) => d is DayOfWeek.Saturday or DayOfWeek.Sunday;

static string Kvadrant(Tacka t) => t switch
{
    (0, _) or (_, 0) => "na osi",
    ( > 0, > 0) => "I",
    ( < 0, > 0) => "II",
    ( < 0, < 0) => "III",
    _ => "IV",
};

static string Status(int ocjena, bool prijavljen) => (ocjena, prijavljen) switch
{
    ( > 5, _) => "položen",
    (5, true) => "pao, prijavljen popravni",
    (5, false) => "pao",
    _ => "nepoznato",
};

static string Izvrsi(string[] args) => args switch
{
    ["upisi", var ime, var prezime] => $"Upisan: {ime} {prezime}",
    ["ocjena", var indeks, var o] when int.TryParse(o, out int n) && n is >= 5 and <= 10
        => $"{indeks} dobio ocjenu {n}",
    ["ocjena", ..] => "Ocjena mora biti broj od 5 do 10.",
    ["pomoc", .. var ostalo] => $"Pomoć za: {string.Join(' ', ostalo)}",
    [] => "Prazna komanda.",
    _ => "Nepoznata komanda.",
};

record Adresa(string Grad, string PostanskiBroj);
record Student(string Ime, Adresa? Adresa, double Prosjek);
record Tacka(int X, int Y);

// Vježba 11 - N-torke (knjiga, odjeljak 8.5, str. 338-343)

// 1. Kreiranje i imena elemenata
var tacka = (3, 6);                  // tip (int, int)
(int a, int b) imenovana = (3, 6);   // imena u tipu
var druga = (a: 3, b: 6);            // imena u literalu

Console.WriteLine($"{tacka.Item1} i {tacka.Item2}");
Console.WriteLine($"a je {druga.a}, b je {druga.b}");
Console.WriteLine(imenovana.Item1);  // Item1 postoji i kad elementi imaju imena

string ime = "Ajna";
int godina = 2;
var student = (ime, godina);         // imena se preuzimaju od varijabli
Console.WriteLine($"{student.ime}, {student.godina}. godina");
Console.WriteLine(student);          // ToString: (Ajna, 2)

// 2. N-torka je promjenjiva struktura: dodjela pravi kopiju
var par = (3, 6);
par.Item1 = 99;                      // dozvoljeno, Item1 je javno polje
var kopija = par;
kopija.Item2 = 0;
Console.WriteLine($"{par} {kopija}");

// 3. Metoda koja vraća više vrijednosti
int[] bodovi = [45, 87, 63, 99, 51];
var (min, max) = MinMax(bodovi);
Console.WriteLine($"Min = {min}, max = {max}");

var granice = MinMax([7, 3, 9]);
Console.WriteLine($"{granice.Min}..{granice.Max}");

// 4. Dekonstrukcija
var (ime2, _, grad) = ("Tarik", "Begić", "Zenica");  // _ odbacuje element
Console.WriteLine($"{ime2} iz grada {grad}");

int x = 1, y = 2;
(x, y) = (y, x);                     // zamjena bez pomoćne varijable
Console.WriteLine($"x = {x}, y = {y}");

var s = new Student("Emina", "Hodžić", "PF-2001");
var (sIme, sPrezime, _) = s;         // radi jer klasa ima Deconstruct
Console.WriteLine($"{sPrezime}, {sIme}");

var ocjene = new Dictionary<string, int> { ["OOP"] = 10, ["Matematika"] = 8 };
foreach (var (predmet, ocjena) in ocjene)   // KeyValuePair se dekonstruiše
{
    Console.WriteLine($"{predmet}: {ocjena}");
}

// 5. Poređenje po sadržaju
var t1 = ("oop", 3);
(string Predmet, int Semestar) t2 = ("oop", 3);
Console.WriteLine(t1 == t2);         // True: imena se ne porede

var polozeni = new HashSet<(string Predmet, int Semestar)> { ("oop", 3) };
Console.WriteLine(polozeni.Contains(("oop", 3)));

/// <summary>Vraća najmanju i najveću vrijednost niza.</summary>
/// <exception cref="ArgumentException">Niz je prazan.</exception>
static (int Min, int Max) MinMax(int[] ulaz)
{
    if (ulaz.Length == 0)
        throw new ArgumentException("Niz ne smije biti prazan.", nameof(ulaz));

    int min = int.MaxValue;
    int max = int.MinValue;
    foreach (int v in ulaz)
    {
        if (v < min) min = v;
        if (v > max) max = v;
    }
    return (min, max);
}

class Student(string ime, string prezime, string indeks)
{
    public string Ime => ime;
    public string Prezime => prezime;
    public string Indeks => indeks;

    public void Deconstruct(out string i, out string p, out string x)
    {
        i = ime;
        p = prezime;
        x = indeks;
    }
}

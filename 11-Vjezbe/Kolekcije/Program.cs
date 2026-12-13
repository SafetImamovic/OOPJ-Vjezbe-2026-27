// Vježba 11 - Kolekcije (knjiga, poglavlje 10, str. 434-478)

// ---------- 1. List<T> ----------
Console.WriteLine("== List<T> ==");
List<string> predmeti = ["Matematika", "Fizika", "Programiranje"];
predmeti.Add("Baze podataka");
predmeti.Insert(1, "Diskretna matematika");
predmeti.Remove("Fizika");
Console.WriteLine($"{predmeti.Count}: {string.Join(" | ", predmeti)}");
Console.WriteLine($"IndexOf(Programiranje) = {predmeti.IndexOf("Programiranje")}");

// Count naspram Capacity
List<int> bodovi = [];
for (int i = 1; i <= 5; i++)
{
    bodovi.Add(i * 10);
    Console.WriteLine($"Count = {bodovi.Count}, Capacity = {bodovi.Capacity}");
}

// Remove uklanja prvo pojavljivanje, RemoveAll sve po uslovu
List<int> ocjene = [8, 9, 5, 8, 10, 5];
ocjene.Remove(8);
int uklonjeno = ocjene.RemoveAll(o => o == 5);
Console.WriteLine($"Uklonjeno {uklonjeno}, ostalo: {string.Join(", ", ocjene)}");

// Ne mijenjati listu dok je obilazimo
try
{
    foreach (int o in ocjene)
    {
        if (o == 9) ocjene.Add(6);
    }
}
catch (InvalidOperationException e)
{
    Console.WriteLine($"Izuzetak: {e.Message}");
}

// Pretraga i sortiranje
List<Student> studenti =
[
    new("Amina", 9.2),
    new("Tarik", 7.4),
    new("Lejla", 8.8),
];
Student? odlican = studenti.Find(s => s.Prosjek > 9.0);
Console.WriteLine($"Find: {odlican?.Ime ?? "nema"}");
Console.WriteLine($"Exists < 7: {studenti.Exists(s => s.Prosjek < 7.0)}");

studenti.Sort((a, b) => b.Prosjek.CompareTo(a.Prosjek));   // opadajuće
Console.WriteLine($"Po prosjeku: {string.Join(", ", studenti.Select(s => s.Ime))}");

// ---------- 2. Dictionary<TKey, TValue> ----------
Console.WriteLine("\n== Dictionary<TKey, TValue> ==");
var poeni = new Dictionary<string, int>
{
    ["Amina"] = 92,
    ["Tarik"] = 74,
};
poeni["Amina"] = 95;                          // indekser prepisuje
Console.WriteLine($"TryAdd(Amina): {poeni.TryAdd("Amina", 50)}");

if (poeni.TryGetValue("Tarik", out int tarik))
    Console.WriteLine($"Tarik ima {tarik} bodova.");

Console.WriteLine($"Lejla: {poeni.GetValueOrDefault("Lejla", -1)}");

try
{
    Console.WriteLine(poeni["Samir"]);
}
catch (KeyNotFoundException)
{
    Console.WriteLine("Samir: KeyNotFoundException");
}

foreach (var (ime, b) in poeni)
{
    Console.WriteLine($"{ime} -> {b}");
}

// Grupisanje: za svaki predmet lista ocjena
var poPredmetu = new Dictionary<string, List<int>>();
DodajOcjenu("Programiranje", 9);
DodajOcjenu("Matematika", 7);
DodajOcjenu("Programiranje", 10);
foreach (var (predmet, lista) in poPredmetu)
{
    Console.WriteLine($"{predmet}: {string.Join(", ", lista)} (prosjek {lista.Average():F2})");
}

// Zapis kao ključ: Equals i GetHashCode su već ispravni
var upisani = new Dictionary<Indeks, string>
{
    [new Indeks(2024, 15)] = "Amina",
    [new Indeks(2024, 16)] = "Tarik",
};
Console.WriteLine($"Indeks 2024/16: {upisani[new Indeks(2024, 16)]}");

// ---------- 3. HashSet<T> ----------
Console.WriteLine("\n== HashSet<T> ==");
HashSet<string> prijavljeni = [];
Console.WriteLine(prijavljeni.Add("Amina"));  // True
Console.WriteLine(prijavljeni.Add("Amina"));  // False: već postoji

HashSet<string> oop = ["Amina", "Tarik", "Lejla", "Emir"];
HashSet<string> baze = ["Lejla", "Emir", "Selma"];

var oba = new HashSet<string>(oop);
oba.IntersectWith(baze);
var biloKoji = new HashSet<string>(oop);
biloKoji.UnionWith(baze);
var samoOop = new HashSet<string>(oop);
samoOop.ExceptWith(baze);
Console.WriteLine($"Oba: {string.Join(", ", oba)}");
Console.WriteLine($"Bilo koji: {string.Join(", ", biloKoji)}");
Console.WriteLine($"Samo OOP: {string.Join(", ", samoOop)}");

// ---------- 4. Queue<T> i Stack<T> ----------
Console.WriteLine("\n== Queue<T> i Stack<T> ==");
Queue<string> salter = new();
salter.Enqueue("Ajna");
salter.Enqueue("Sajra");
salter.Enqueue("Emina");
Console.WriteLine($"Na redu je: {salter.Peek()}");
while (salter.TryDequeue(out string? naRedu))
{
    Console.WriteLine($"Uslužen: {naRedu}");
}

Stack<string> historija = new();
historija.Push("Otvoren dosje");
historija.Push("Upisana ocjena 9");
historija.Push("Ispravljena ocjena na 10");
Console.WriteLine($"Poništeno: {historija.Pop()}");
Console.WriteLine($"Sada je na vrhu: {historija.Peek()}");

void DodajOcjenu(string predmet, int ocjena)
{
    if (!poPredmetu.TryGetValue(predmet, out List<int>? lista))
    {
        lista = [];
        poPredmetu[predmet] = lista;
    }
    lista.Add(ocjena);
}

record Student(string Ime, double Prosjek);
record Indeks(int Godina, int Broj);

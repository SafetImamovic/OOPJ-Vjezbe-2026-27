// Vježba 10 - Stabla izraza i anonimni tipovi (knjiga, odjeljci 7.5 i 7.6)
using System.Linq.Expressions;

// 1. Ista lambda kao delegat i kao stablo izraza
Console.WriteLine("== 1. Delegat i stablo izraza ==");
Func<int, bool> kaoDelegat = x => x > 5 && x < 10;
Expression<Func<int, bool>> kaoStablo = x => x > 5 && x < 10;

Console.WriteLine($"Delegat(7): {kaoDelegat(7)}");    // delegat možemo samo pozvati
Console.WriteLine($"Stablo:     {kaoStablo}");        // stablo možemo i pregledati
Console.WriteLine($"Korijen:    {kaoStablo.Body.NodeType}");

var bin = (BinaryExpression)kaoStablo.Body;
Console.WriteLine($"Lijevo:     {bin.Left}  ({bin.Left.NodeType})");
Console.WriteLine($"Desno:      {bin.Right}  ({bin.Right.NodeType})");

Func<int, bool> preveden = kaoStablo.Compile();       // stablo -> delegat
Console.WriteLine($"Compile(12): {preveden(12)}");

// 2. Anonimni tipovi
Console.WriteLine("\n== 2. Anonimni tipovi ==");
var osoba = new { Ime = "Mujo", Prezime = "Mujić", Godine = 30 };
Console.WriteLine($"{osoba.Ime} {osoba.Prezime}, {osoba.Godine}");
Console.WriteLine(osoba);                             // generisani ToString
// osoba.Godine = 31;                                 // CS0200: svojstva su samo za čitanje

// 3. Jednakost i with
Console.WriteLine("\n== 3. Jednakost i with ==");
var a = new { Grad = "Zenica", PostanskiBroj = 72000 };
var b = new { Grad = "Zenica", PostanskiBroj = 72000 };
Console.WriteLine($"a.Equals(b): {a.Equals(b)}");     // poredi vrijednosti
Console.WriteLine($"a == b:      {a == b}");          // poredi reference
var c = a with { PostanskiBroj = 72101 };             // kopija sa izmjenom (C# 10)
Console.WriteLine($"c: {c}, a: {a}");

// 4. Projekcija: glavna upotreba anonimnih tipova
Console.WriteLine("\n== 4. Projekcija ==");
Student[] studenti =
[
    new("Ajna", "Hodžić", 9.4, 2),
    new("Haris", "Kovač", 7.8, 1),
    new("Emina", "Begić", 8.6, 2),
];

var pregled = studenti
    .Where(s => s.Godina == 2)
    .Select(s => new { s.Ime, Inicijal = s.Prezime[0], s.Prosjek });

foreach (var p in pregled)
{
    Console.WriteLine($"{p.Ime} {p.Inicijal}. - {p.Prosjek:F1}");
}

record Student(string Ime, string Prezime, double Prosjek, int Godina);

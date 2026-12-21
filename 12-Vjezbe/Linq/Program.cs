// Vježba 12 - LINQ (knjiga, odjeljci 12.1-12.7, str. 524-545)

Student[] studenti =
[
    new("Ajna", "Zenica", 87),
    new("Tarik", "Kakanj", 48),
    new("Emina", "Zenica", 92),
    new("Lejla", "Travnik", 96),
    new("Emir", "Kakanj", 71),
    new("Hana", "Travnik", 55),
    new("Amar", "Zenica", 63),
];

// 1. Query i method sintaksa: isti upit, dva zapisa
Naslov("1. Query i method sintaksa");

var upitQuery =
    from s in studenti
    where s.Bodovi >= 55
    orderby s.Bodovi descending
    select s.Ime;

var upitMethod = studenti
    .Where(s => s.Bodovi >= 55)
    .OrderByDescending(s => s.Bodovi)
    .Select(s => s.Ime);

Console.WriteLine(string.Join(", ", upitQuery));
Console.WriteLine(string.Join(", ", upitMethod));

// 2. Odloženo izvršavanje: upit je recept, a ne rezultat
Naslov("2. Odloženo izvršavanje");

List<int> brojevi = [1, 2, 3, 4, 5];
var veciOdDva = brojevi.Where(b =>
{
    Console.Write($"[provjeravam {b}] ");
    return b > 2;
});
Console.WriteLine("Upit je definisan, ali nijedan element još nije provjeren.");

brojevi.Add(6);   // izmjena izvora PRIJE obilaska: upit će vidjeti i 6

foreach (int b in veciOdDva)
{
    Console.WriteLine($"-> {b}");
}

Console.WriteLine($"Count() ponovo obilazi izvor: {veciOdDva.Count()}");

int faktor = 10;
var pomnozeni = new[] { 1, 2, 3 }.Select(b => b * faktor);
faktor = 20;   // lambda je zarobila varijablu, ne vrijednost
Console.WriteLine($"Zamka: {string.Join(", ", pomnozeni)}");

// 3. Filtriranje i projekcija
Naslov("3. Where, Select, SelectMany");

var pregled = studenti
    .Where(s => s.Grad == "Zenica")
    .Select(s => new { s.Ime, Polozio = s.Bodovi >= 55 });   // anonimni tip
foreach (var p in pregled)
{
    Console.WriteLine($"{p.Ime,-6} položio: {p.Polozio}");
}

Console.WriteLine(string.Join(", ", studenti.Take(3).Select((s, i) => $"{i + 1}. {s.Ime}")));

string[] recenice = ["LINQ je super", "async je isto super"];
var rijeci = recenice.SelectMany(r => r.Split(' '));   // niz nizova -> jedna sekvenca
Console.WriteLine(string.Join(" | ", rijeci));

// 4. Sortiranje
Naslov("4. OrderBy, ThenBy");

foreach (var s in studenti.OrderBy(s => s.Grad).ThenByDescending(s => s.Bodovi))
{
    Console.WriteLine($"{s.Grad,-8} {s.Ime,-6} {s.Bodovi}");
}

// 5. Grupisanje
Naslov("5. GroupBy");

foreach (var grupa in studenti.GroupBy(s => s.Grad).OrderBy(g => g.Key))
{
    Console.WriteLine($"{grupa.Key,-8} {grupa.Count()} stud., prosjek {grupa.Average(s => s.Bodovi):F1}: " +
                      string.Join(", ", grupa.Select(s => s.Ime)));
}

// 6. Agregacija i kvantifikatori
Naslov("6. Agregacija i kvantifikatori");

Console.WriteLine($"Count: {studenti.Length}, položilo: {studenti.Count(s => s.Bodovi >= 55)}");
Console.WriteLine($"Sum: {studenti.Sum(s => s.Bodovi)}, Average: {studenti.Average(s => s.Bodovi):F2}");
Console.WriteLine($"Max: {studenti.Max(s => s.Bodovi)} (samo broj), MaxBy: {studenti.MaxBy(s => s.Bodovi)}");
Console.WriteLine($"Any < 50: {studenti.Any(s => s.Bodovi < 50)}, All >= 40: {studenti.All(s => s.Bodovi >= 40)}");

// 7. Dohvat jednog elementa
Naslov("7. First, FirstOrDefault, Single");

Console.WriteLine(studenti.First(s => s.Grad == "Travnik"));
Student? izMostara = studenti.FirstOrDefault(s => s.Grad == "Mostar");
Console.WriteLine($"Iz Mostara: {izMostara?.Ime ?? "nema"}");

try
{
    Student jedini = studenti.Single(s => s.Grad == "Zenica");
}
catch (InvalidOperationException ex)
{
    Console.WriteLine($"Single: {ex.Message}");
}

// 8. Particionisanje i skupovne operacije
Naslov("8. Take, Skip, Chunk, Distinct, Except");

var rang = studenti.OrderByDescending(s => s.Bodovi).Select(s => s.Ime).ToList();
Console.WriteLine($"Top 3: {string.Join(", ", rang.Take(3))}; ostali: {string.Join(", ", rang.Skip(3))}");

foreach (string[] par in rang.Chunk(2))
{
    Console.WriteLine($"Par za projekat: {string.Join(" + ", par)}");
}

Console.WriteLine($"Gradovi: {string.Join(", ", studenti.Select(s => s.Grad).Distinct())}");
string[] upisaliOop = ["Ajna", "Tarik", "Lejla"];
Console.WriteLine($"Nisu upisali OOP: {string.Join(", ", studenti.Select(s => s.Ime).Except(upisaliOop))}");

// 9. Konverzija: rezultat upita u kolekciju (odmah se izvršava)
Naslov("9. ToList, ToDictionary, ToLookup");

Dictionary<string, int> bodoviPoImenu = studenti.ToDictionary(s => s.Ime, s => s.Bodovi);
Console.WriteLine($"Lejla ima {bodoviPoImenu["Lejla"]} bodova");

ILookup<string, Student> poGradu = studenti.ToLookup(s => s.Grad);
Console.WriteLine($"Iz Kaknja: {string.Join(", ", poGradu["Kakanj"].Select(s => s.Ime))}");
Console.WriteLine($"Iz Mostara: {poGradu["Mostar"].Count()} (lookup ne baca izuzetak za nepostojeći ključ)");

// 10. Noviji operatori (.NET 9): CountBy i Index
Naslov("10. CountBy, Index");

foreach (var (grad, broj) in studenti.CountBy(s => s.Grad))
{
    Console.WriteLine($"{grad}: {broj}");
}

foreach (var (i, ime) in rang.Index().Take(3))
{
    Console.WriteLine($"{i + 1}. mjesto: {ime}");
}

// 11. Spajanje: Join i LeftJoin (.NET 10)
Naslov("11. Join, LeftJoin");

Grad[] gradovi = [new("Zenica", "72000"), new("Kakanj", "72240"), new("Travnik", "72270"), new("Mostar", "88000")];

var saPostanskim = studenti.Take(3).Join(
    gradovi,
    s => s.Grad,
    g => g.Naziv,
    (s, g) => $"{s.Ime} ({g.Naziv}, {g.PostanskiBroj})");
Console.WriteLine(string.Join("; ", saPostanskim));

var gradoviIBroj = gradovi
    .LeftJoin(studenti, g => g.Naziv, s => s.Grad, (g, s) => (Grad: g.Naziv, Student: s?.Ime))
    .GroupBy(x => x.Grad)
    .Select(g => $"{g.Key}: {g.Count(x => x.Student is not null)}");
Console.WriteLine(string.Join(", ", gradoviIBroj));

// 12. let u query sintaksi
Naslov("12. let");

var iznadProsjeka =
    from s in studenti
    let razlika = s.Bodovi - studenti.Average(x => x.Bodovi)
    where razlika > 0
    orderby razlika descending
    select $"{s.Ime} (+{razlika:F1})";
Console.WriteLine(string.Join(", ", iznadProsjeka));

static void Naslov(string tekst) => Console.WriteLine($"\n=== {tekst} ===");

record Student(string Ime, string Grad, int Bodovi);

record Grad(string Naziv, string PostanskiBroj);

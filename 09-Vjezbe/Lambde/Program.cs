// Vježba 09 - Lambda izrazi (knjiga, odjeljak 7.3)

// 1. Sintaksa
Console.WriteLine("== 1. Sintaksa ==");
Func<int, int> kvadrat = x => x * x;                     // jedan parametar, bez zagrada
Func<int, int, bool> jednaki = (x, y) => x == y;         // dva parametra
Action pozdravSvima = () => Console.WriteLine("Zdravo svima!");
Action<string> pozdrav = ime =>
{
    string tekst = $"Zdravo, {ime}!";                    // blok naredbi
    Console.WriteLine(tekst);
};

Console.WriteLine(kvadrat(5));
Console.WriteLine(jednaki(3, 4));
pozdravSvima();
pozdrav("Ajna");

// 2. Lambda kao argument (umjesto posebne metode)
Console.WriteLine("\n== 2. Lambda kao argument ==");
int[] brojevi = [4, 7, 10, 13, 16];
Console.WriteLine(string.Join(", ", Filtriraj(brojevi, x => x % 2 == 0)));
Console.WriteLine(string.Join(", ", Filtriraj(brojevi, x => x > 10)));

// 3. Prirodni tip (C# 10+)
Console.WriteLine("\n== 3. Prirodni tip ==");
var kraciOd = (int x, string s) => s.Length < x;
Console.WriteLine(kraciOd.GetType());                    // Func`3[Int32, String, Boolean]
// var greska = x => x * x;                              // CS8917: tip se ne može zaključiti

// 4. Odbacivanje parametara
Console.WriteLine("\n== 4. Discard ==");
EventHandler obradjivac = (_, _) => Console.WriteLine("Događaj!");
obradjivac(null, EventArgs.Empty);

// 5. Closure: lambda hvata varijablu, ne vrijednost
Console.WriteLine("\n== 5. Closure ==");
int faktor = 2;
Func<int, int> mnozilac = n => n * faktor;
Console.WriteLine(mnozilac(3));                          // 6
faktor = 10;
Console.WriteLine(mnozilac(3));                          // 30

Func<int> brojacA = NapraviBrojac();
Func<int> brojacB = NapraviBrojac();
Console.WriteLine($"A: {brojacA()} {brojacA()} {brojacA()}");
Console.WriteLine($"B: {brojacB()}");

// 6. Zamka: brojač petlje for
Console.WriteLine("\n== 6. Zamka for ==");
var akcije = new List<Action>();
for (int i = 0; i < 3; i++)
{
    akcije.Add(() => Console.Write($"{i} "));            // sve hvataju ISTU varijablu i
}
foreach (var a in akcije) a();
Console.WriteLine(" <- for, bez kopije");

akcije.Clear();
for (int i = 0; i < 3; i++)
{
    int kopija = i;                                      // nova varijabla u svakoj iteraciji
    akcije.Add(() => Console.Write($"{kopija} "));
}
foreach (var a in akcije) a();
Console.WriteLine(" <- for, sa kopijom");

// 7. Statička lambda: ne smije hvatati
const int Granica = 18;
Func<int, bool> punoljetan = static godine => godine >= Granica;   // konstanta je dozvoljena
// Func<int, int> puta = static x => x * faktor;                   // CS8820
Console.WriteLine($"\n== 7. static ==\n{punoljetan(20)}");

static Func<int> NapraviBrojac()
{
    int stanje = 0;                                      // živi i nakon povratka iz metode
    return () => ++stanje;
}

static List<int> Filtriraj(IEnumerable<int> ulaz, Func<int, bool> uslov)
{
    var rezultat = new List<int>();
    foreach (int x in ulaz)
    {
        if (uslov(x)) rezultat.Add(x);
    }
    return rezultat;
}

// Vježba 10 - Metode proširenja (knjiga, odjeljak 8.4)
using Prosirenja;

// 1. Proširenje za string: poziv izgleda kao metoda tipa string
Console.WriteLine("== 1. Proširenje za string ==");
Console.WriteLine("Zenica".PocinjeVelikimSlovom());               // True
Console.WriteLine("Ajna Hodžić".Inicijali());                     // A.H.
Console.WriteLine(StringProsirenja.PocinjeVelikimSlovom("Zenica")); // isti poziv nakon prevođenja

// 2. Proširenje nad interfejsom: vrijedi za niz, listu, ...
Console.WriteLine("\n== 2. Proširenje nad IEnumerable<T> ==");
List<Ispit> ispiti =
[
    new("Matematika 1", 8),
    new("Programiranje 1", 10),
    new("Fizika", 7),
];
Console.WriteLine($"Prosjek: {ispiti.Prosjek():F2}");
ispiti.Ispisi("Položeni ispiti");
new[] { "Zenica", "Tuzla" }.Ispisi("Gradovi");

// 3. Razrješavanje je statičko, prema tipu varijable
Console.WriteLine("\n== 3. Statičko razrješavanje ==");
Ispit ispit = ispiti[0];
object o = ispit;
Console.WriteLine(ispit.Oznaka());   // proširenje za Ispit
Console.WriteLine(o.Oznaka());       // proširenje za object
string? prazan = null;
Console.WriteLine(prazan.JePrazan()); // poziv nad null radi: to je statička metoda

// 4. Zadatak: unos broja bez izuzetaka (nullable + TryParse + proširenja)
Console.WriteLine("\n== 4. Zadatak ==");
string?[] unosi = ["42", "  7 ", "sedam", "", null];
foreach (string? unos in unosi)
{
    int? broj = unos.KaoBroj();
    Console.WriteLine($"'{unos ?? "null"}' -> {broj.IliNA()}");
}

record Ispit(string Predmet, int Ocjena);

namespace Prosirenja
{
    static class StringProsirenja
    {
        public static bool PocinjeVelikimSlovom(this string s) =>
            !string.IsNullOrEmpty(s) && char.IsUpper(s[0]);

        public static string Inicijali(this string punoIme) =>
            string.Concat(punoIme
                .Split(' ', StringSplitOptions.RemoveEmptyEntries)
                .Select(dio => $"{dio[0]}."));

        public static bool JePrazan(this string? s) => string.IsNullOrEmpty(s);

        // Zadatak: broj ili null, nikad izuzetak
        public static int? KaoBroj(this string? tekst) =>
            int.TryParse(tekst?.Trim(), out int broj) ? broj : null;
    }

    static class NullableProsirenja
    {
        public static string IliNA(this int? broj) => broj?.ToString() ?? "N/A";
    }

    static class IspitProsirenja
    {
        public static double Prosjek(this IEnumerable<Ispit> ispiti) =>
            ispiti.Average(i => i.Ocjena);

        public static string Oznaka(this Ispit i) => $"ispit {i.Predmet}";

        public static string Oznaka(this object o) => "neki objekat";

        public static void Ispisi<T>(this IEnumerable<T> izvor, string naslov)
        {
            Console.WriteLine($"{naslov}:");
            foreach (T x in izvor)
            {
                Console.WriteLine($"  - {x}");
            }
        }
    }
}

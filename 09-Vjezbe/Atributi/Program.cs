using System.Reflection;

var korisnik = new Korisnik { Ime = "Hamo", Prezime = "" };
Console.WriteLine("Validiramo unos...");
Validiraj(korisnik);

// Citanje atributa sa metode
var metoda = typeof(Korisnik).GetMethod(nameof(Korisnik.Ispisi))!;
var opis = metoda.GetCustomAttribute<OpisAttribute>();
Console.WriteLine($"Opis metode {metoda.Name}: {opis?.Tekst}");

// Obsolete: kompajler daje upozorenje CS0618 na ovom pozivu
#pragma warning disable CS0618
korisnik.StaraMetoda();
#pragma warning restore CS0618

static void Validiraj(object obj)
{
    foreach (PropertyInfo prop in obj.GetType().GetProperties())
    {
        if (!Attribute.IsDefined(prop, typeof(ObaveznoAttribute)))
            continue;

        var vrijednost = prop.GetValue(obj) as string;
        if (string.IsNullOrWhiteSpace(vrijednost))
            Console.WriteLine($"Polje {prop.Name} je obavezno.");
    }
}

[AttributeUsage(AttributeTargets.Property)]
public class ObaveznoAttribute : Attribute { }

[AttributeUsage(AttributeTargets.Method)]
public class OpisAttribute(string tekst) : Attribute
{
    public string Tekst { get; } = tekst;
}

public class Korisnik
{
    [Obavezno] public string? Ime { get; set; }
    [Obavezno] public string? Prezime { get; set; }
    public string? Email { get; set; }

    [Opis("Ispisuje korisnika na konzolu.")]
    public void Ispisi() => Console.WriteLine($"{Ime} {Prezime}");

    [Obsolete("Zastarjela metoda, koristiti Ispisi().")]
    public void StaraMetoda() => Console.WriteLine("Stari kod...");
}

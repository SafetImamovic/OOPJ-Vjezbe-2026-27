# 11 - N-torke, zapisi, prepoznavanje obrazaca i kolekcije

> Knjiga (2. izdanje): poglavlje 8, odjeljci 8.5 N-torke (str. 338-343), 8.6 Zapisi (str. 343-351) i 8.7 Prepoznavanje obrazaca (str. 351-361); poglavlje 10 Kolekcije (str. 434-478), od toga detaljno 10.1-10.8 i 10.15. Prethodno: [10 - Izuzeci, nullable i metode proširenja](../10-Vjezbe/10%20-%20Izuzeci,%20nullable%20i%20metode%20prosirenja.md).

> [!NOTE]
> **Cilj ove vježbe**
> Nakon ove vježbe trebali biste:
> 1. napisati metodu koja vraća n-torku i rezultat dekonstruisati u varijable,
> 2. objasniti šta kompajler generiše za `record` i šta radi izraz `with` (i zašto je kopija plitka),
> 3. pisati izraz `switch` sa obrascima tipa, relacijskim, logičkim, obrascima svojstva, pozicijskim obrascima i obrascima liste,
> 4. koristiti `List<T>`, `Dictionary<TKey, TValue>`, `HashSet<T>`, `Queue<T>` i `Stack<T>` i znati koliko koja operacija košta,
> 5. za zadati problem izabrati odgovarajuću kolekciju.

Kod uz ovu vježbu: [NTorke](NTorke/Program.cs), [Zapisi](Zapisi/Program.cs), [Obrasci](Obrasci/Program.cs), [Kolekcije](Kolekcije/Program.cs), [Statistika](Statistika/Program.cs) (rješenje zadatka 2), [Evidencija](Evidencija/Program.cs) (rješenje zadatka 6), [Postfiks](Postfiks/Program.cs) (zadatak za samostalni rad). Pokrenite sa `dotnet run` iz foldera projekta.

> [!TIP]
> Ispisi u ovim bilješkama su sa računara podešenog na englesku kulturu, pa decimalni broj izgleda kao `9.50`. Na računaru sa bosanskom kulturom (kao u knjizi) bit će `9,50`. Formatiranje i kulture radimo na sljedećim vježbama.

---

## 1. N-torke

_Knjiga: odjeljak 8.5, str. 338-343. Kod: [NTorke](NTorke/Program.cs)._

N-torka (tuple) spaja nekoliko vrijednosti u jednu, bez pisanja posebnog tipa. Piše se listom vrijednosti u zagradama:

```csharp
var tacka = (3, 6);                  // tip (int, int)
(int a, int b) imenovana = (3, 6);   // imena u tipu
var druga = (a: 3, b: 6);            // imena u literalu

Console.WriteLine(tacka.Item1);      // 3
Console.WriteLine(druga.b);          // 6
Console.WriteLine(imenovana.Item1);  // 3: Item1 postoji i kad elementi imaju imena
```

Iza ovog zapisa stoji struktura `System.ValueTuple<...>`. Imena `a` i `b` postoje samo za kompajler; u prevedenom kodu su to `Item1` i `Item2`.

> [!warning]
> **N-torka je promjenjiva.** `ValueTuple` je struktura sa javnim **poljima**, pa je `par.Item1 = 99;` ispravan kod (u 1. izdanju knjige piše suprotno, to je ispravljeno). Pošto je struktura, dodjela pravi **kopiju**:
> ```csharp
> var par = (3, 6);
> par.Item1 = 99;
> var kopija = par;
> kopija.Item2 = 0;
> Console.WriteLine($"{par} {kopija}");   // (99, 6) (99, 0)
> ```

### 1.1 Vraćanje više vrijednosti

Najčešća upotreba: metoda treba vratiti više podataka. To je čitljivije od `out` parametara.

```csharp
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

var granice = MinMax([7, 3, 9]);
Console.WriteLine($"{granice.Min}..{granice.Max}");   // 3..9
```

> [!TIP]
> Komentar sa `///` je XML dokumentacija: Visual Studio ga prikazuje kad pređete mišem preko poziva `MinMax`. Oznaka `<exception>` navodi koji izuzetak metoda baca i kada, pa pozivalac zna šta treba uhvatiti. Dobra je praksa dokumentovati svaku metodu koja baca izuzetak.
>
> Za razliku od Jave, C# nema *checked* izuzetke: u Javi je `throws IOException` dio potpisa metode i kompajler traži da se izuzetak uhvati ili proslijedi dalje. U C# kompajler to ne provjerava, pa tu ulogu preuzima `<exception>` u dokumentaciji. Tako je dokumentovana i cijela .NET biblioteka (npr. sekcija *Exceptions* za `int.Parse`).
>
> Više: [XML dokumentacijski komentari](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/xmldoc/) i [preporučene oznake](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/xmldoc/recommended-tags) (`<summary>`, `<param>`, `<returns>`, `<exception>`...).

### 1.2 Dekonstrukcija

Dekonstrukcija rastavlja n-torku na zasebne varijable. Element koji nas ne zanima zamjenjujemo odbacivanjem `_`:

```csharp
var (min, max) = MinMax(bodovi);                       // nove varijable
var (ime, _, grad) = ("Tarik", "Begić", "Zenica");     // drugi element odbacujemo

int x = 1, y = 2;
(x, y) = (y, x);                                       // zamjena bez pomoćne varijable

foreach (var (predmet, ocjena) in ocjene)              // KeyValuePair iz rječnika
    Console.WriteLine($"{predmet}: {ocjena}");
```

Dekonstruisati se može **svaki** tip koji ima metodu `Deconstruct` sa `out` parametrima:

```csharp
class Student(string ime, string prezime, string indeks)
{
    public void Deconstruct(out string i, out string p, out string x)
    {
        i = ime;
        p = prezime;
        x = indeks;
    }
}

var (sIme, sPrezime, _) = new Student("Emina", "Hodžić", "PF-2001");
```

### 1.3 Poređenje

N-torke se porede **po sadržaju**, element po element. Imena se ne porede:

```csharp
var t1 = ("oop", 3);
(string Predmet, int Semestar) t2 = ("oop", 3);
Console.WriteLine(t1 == t2);   // True
```

Zato n-torka može biti i ključ rječnika ili element skupa: `HashSet<(string Predmet, int Semestar)>`.

> [!question]- Pitanje 1
> Šta ispisuje kod?
> ```csharp
> var a = (Ime: "Ajna", Godina: 2);
> var b = a;
> b.Godina++;
> Console.WriteLine($"{a.Godina} {b.Godina} {a == b}");
> ```

> [!check]- Odgovor
> `2 3 False`. N-torka je struktura, pa `b = a` pravi kopiju. Izmjena `b` ne utiče na `a`, a poređenje po sadržaju daje `False` jer se godine razlikuju.

> [!example]- Za one koji žele više: `System.Tuple`
> Postoji i starija klasa `System.Tuple` (C# 4). Ona je referentni tip, svojstva `Item1`, `Item2` su samo za čitanje i nema podršku u sintaksi jezika (nema imena elemenata ni dekonstrukcije u ovom obliku). U novom kodu koristimo n-torke iz jezika. Pretvaranje: `stari.ToValueTuple()`.

### Isprobajmo zajedno

> [!TIP]
> **Isprobajmo zajedno:** napišite metodu `Podijeli(int a, int b)` koja vraća n-torku `(int Kolicnik, int Ostatak)`. Rezultat poziva `Podijeli(17, 5)` dekonstruišite u dvije varijable i ispišite `17 = 5 * 3 + 2`.

> [!check]- Odgovor
> ```csharp
> static (int Kolicnik, int Ostatak) Podijeli(int a, int b) => (a / b, a % b);
>
> var (k, o) = Podijeli(17, 5);
> Console.WriteLine($"17 = 5 * {k} + {o}");
> ```

> [!TIP]
> **Isprobajmo zajedno:** za `int a = 1, b = 2, c = 3;` "zarotirajte" vrijednosti tako da `a` dobije vrijednost `b`, `b` vrijednost `c`, a `c` vrijednost `a`. Napišite to u **jednom redu**, bez pomoćne varijable, i ispišite `a b c`.

> [!check]- Odgovor
> ```csharp
> (a, b, c) = (b, c, a);
> Console.WriteLine($"{a} {b} {c}");   // 2 3 1
> ```
> Desna strana se izračuna cijela, pa se tek onda dodjeljuje lijevoj, pa nijedna vrijednost se ne izgubi.

> [!TIP]
> **Isprobajmo zajedno:** prije pokretanja pogodite šta ispisuju ova tri reda, pa provjerite:
> ```csharp
> var t = (Ime: "Ajna", Godina: 2);
> Console.WriteLine(t);
> Console.WriteLine(t == ("Ajna", 2));
> Console.WriteLine(t.Item2);
> ```

> [!check]- Odgovor
> `(Ajna, 2)`, `True`, `2`. Imena elemenata ne ulaze ni u ispis ni u poređenje: postoje samo za kompajler, a ispod njih su i dalje `Item1` i `Item2`.

> [!TIP]
> **Isprobajmo zajedno:** dat je spisak rezultata:
> ```csharp
> List<(string Ime, int Bodovi)> rezultati = [("Ajna", 78), ("Tarik", 91), ("Emina", 85)];
> ```
> Petljom `foreach` pronađite rezultat sa najviše bodova, dekonstruišite ga i ispišite `Tarik (91)`.

> [!check]- Odgovor
> ```csharp
> var najbolji = rezultati[0];
> foreach (var r in rezultati)
>     if (r.Bodovi > najbolji.Bodovi)
>         najbolji = r;
>
> var (ime, bodovi) = najbolji;
> Console.WriteLine($"{ime} ({bodovi})");
> ```
> Zahvaljujući imenima iz tipa liste pišemo `r.Bodovi` umjesto `r.Item2`.

---

## 2. Zadatak: statistika u jednoj n-torki

(Knjiga, zadatak 8.6.) Napišite metodu koja za niz bodova vraća n-torku `(int Min, int Max, double Prosjek, int Polozenih)`. Ispit je položen sa 55 ili više bodova. Rezultat dekonstruišite i ispišite, a zatim pokažite da dvije n-torke sa istim vrijednostima daju `True` pri poređenju operatorom `==`.

> [!check]- Rješenje
> Vidi [Statistika/Program.cs](Statistika/Program.cs).
> ```csharp
> /// <summary>Vraća minimum, maksimum, prosjek i broj položenih ispita (55 ili više bodova).</summary>
> /// <exception cref="ArgumentException">Niz je prazan.</exception>
> static (int Min, int Max, double Prosjek, int Polozenih) Statistika(int[] bodovi)
> {
>     if (bodovi.Length == 0)
>         throw new ArgumentException("Niz ne smije biti prazan.", nameof(bodovi));
>
>     int min = int.MaxValue, max = int.MinValue, zbir = 0, polozenih = 0;
>     foreach (int b in bodovi)
>     {
>         if (b < min) min = b;
>         if (b > max) max = b;
>         zbir += b;
>         if (b >= 55) polozenih++;
>     }
>     return (min, max, (double)zbir / bodovi.Length, polozenih);
> }
>
> var stat = Statistika([45, 87, 63, 99, 51, 72]);
> var (min, max, prosjek, polozenih) = stat;
> var ista = Statistika([72, 51, 99, 63, 87, 45]);   // isti bodovi, drugi redoslijed
> Console.WriteLine($"Iste vrijednosti: {stat == ista}");
> ```
> Ispis:
> ```
> Min: 45, max: 99, prosjek: 69.50, položenih: 4
> Iste vrijednosti: True
> ```
> Pazite na `(double)zbir`: bez pretvaranja bi `417 / 6` bilo cjelobrojno dijeljenje i dalo `69`.

---

## 3. Zapisi (`record`)

_Knjiga: odjeljak 8.6, str. 343-351. Kod: [Zapisi](Zapisi/Program.cs)._

Mnogi tipovi samo nose podatke: student, ispit, adresa, red iz tabele. Kod njih nas zanima **sadržaj**, a ne identitet objekta. Da bi takva klasa radila ispravno, ranije je trebalo ručno napisati konstruktor, svojstva, `Equals`, `GetHashCode`, `==`, `!=` i `ToString`. Zapis (C# 9) to radi umjesto nas:

```csharp
public record Student(string Ime, string Prezime, string Indeks);
```

```csharp
var s1 = new Student("Ajna", "Hodžić", "PF-1234");
var s2 = new Student("Ajna", "Hodžić", "PF-1234");

Console.WriteLine(s1);                        // Student { Ime = Ajna, Prezime = Hodžić, Indeks = PF-1234 }
Console.WriteLine(s1 == s2);                  // True: porede se vrijednosti
Console.WriteLine(ReferenceEquals(s1, s2));   // False: to su dva objekta
var (ime, _, indeks) = s1;                    // Deconstruct je generisan
```

| Šta kompajler generiše | Šta radi |
| ---------------------- | -------- |
| primarni konstruktor | prima sve pozicijske parametre |
| svojstva `init` | jedno javno svojstvo po parametru, postavlja se samo pri kreiranju |
| `Equals`, `GetHashCode`, `==`, `!=` | vrijednosna jednakost: porede se tip i svi članovi |
| `ToString` | ispis oblika `Student { Ime = Ajna, ... }` |
| `Deconstruct` | dekonstrukcija po pozicijama |
| konstruktor kopije | koristi ga izraz `with` |

`record` je i dalje **klasa** (referentni tip, na hipu). Pozicijska svojstva su `init`, pa `s1.Prezime = "Begić";` daje grešku CS8852.

### 3.1 Izraz `with`

Zapis ne mijenjamo, nego pravimo izmijenjenu kopiju (nedestruktivna mutacija):

```csharp
var drugi = s1 with { Indeks = "PF-9999" };
Console.WriteLine(s1 == drugi);   // False, a s1 je netaknut
```

> [!warning]
> **`with` pravi plitku kopiju.** Kopiraju se vrijednosti svojstava. Ako je svojstvo lista, obje kopije pokazuju na **istu** listu:
> ```csharp
> public record Dosije(string Ime, List<int> Ocjene);
>
> var ajna = new Dosije("Ajna", [8, 9]);
> var kopija = ajna with { };
> kopija.Ocjene.Add(10);
> Console.WriteLine(string.Join(", ", ajna.Ocjene));   // 8, 9, 10: promijenjen i original!
>
> var nezavisna = ajna with { Ocjene = [.. ajna.Ocjene] };   // nova lista sa istim elementima
> ```
> Iz istog razloga se nizovi i liste u zapisu porede **po referenci**: dva zapisa sa različitim nizovima istog sadržaja **nisu** jednaka (knjiga, odjeljak 8.6.3).

### 3.2 Zapis sa tijelom

Zapis smije imati metode, izračunata svojstva i validaciju:

```csharp
public record Ispit(string Predmet, int Bodovi)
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

    public bool JePolozen() => Ocjena > 5;
}

Console.WriteLine(new Ispit("OOP", 87));   // Ispit { Predmet = OOP, Bodovi = 87, Ocjena = 9 }
```

Izraz `switch` u svojstvu `Ocjena` koristi relacijske obrasce, koje radimo u dijelu 4.

### 3.3 `record struct`

Od C# 10 zapis može biti i struktura. `record struct` je vrijednosni tip i njegova svojstva su promjenjiva; `readonly record struct` je nepromjenjiv:

```csharp
public readonly record struct Iznos(decimal Vrijednost, string Valuta);

var cijena = new Iznos(12.50m, "KM");
var popust = cijena with { Vrijednost = 10m };
```

**Šta izabrati** (knjiga, tabela 8.6):

| Tip | Jednakost | Promjenjivost | Kada |
| --- | --------- | ------------- | ---- |
| `class` | referentna | promjenjiv | tip sa ponašanjem i identitetom (entitet u bazi) |
| `struct` | vrijednosna | promjenjiv | mala vrijednost (tačka, iznos) |
| `record` | vrijednosna | `init` | podatkovni model koji putuje kroz program |
| `readonly record struct` | vrijednosna | nepromjenjiv | mala nepromjenjiva vrijednost |
| n-torka | vrijednosna | promjenjiva | privremeni rezultat unutar jedne metode |

> [!question]- Pitanje 2
> Zašto je `record` dobar ključ za `Dictionary`, a obična klasa bez redefinisanog `Equals` i `GetHashCode` nije?

> [!check]- Odgovor
> Rječnik traži ključ preko `GetHashCode` (u koju kantu) i `Equals` (koji element u kanti). Obična klasa nasljeđuje verzije iz `object`, koje porede reference, pa novi objekat sa istim podacima nije pronađen. Zapis generiše obje metode po vrijednostima, pa `new Indeks(2024, 16)` pronalazi zapis dodan pod drugim objektom sa istim podacima. Uz to su svojstva `init`, pa se ključ ne može promijeniti nakon dodavanja.

> [!example]- Za one koji žele više: nasljeđivanje zapisa
> Zapis može naslijediti drugi zapis (ali ne običnu klasu). Generisana jednakost poredi i stvarni tip, pa osoba i student sa istim imenom **nisu** jednaki:
> ```csharp
> public record Osoba(string Ime, string Prezime);
> public record Upisani(string Ime, string Prezime, string Indeks) : Osoba(Ime, Prezime);
>
> Osoba osoba = new("Ajna", "Hodžić");
> Osoba student = new Upisani("Ajna", "Hodžić", "PF-1234");
> Console.WriteLine(osoba == student);   // False
> Console.WriteLine(student);            // Upisani { Ime = Ajna, Prezime = Hodžić, Indeks = PF-1234 }
> ```
> `with` nad varijablom tipa `Osoba` čuva stvarni tip (`Upisani`), jer poziva virtuelnu metodu za kopiranje.

> [!example]- Za one koji žele više: validacija sa `field` (C# 14)
> Da bi se provjera bodova izvršila i u konstruktoru i u izrazu `with`, knjiga (Kod 8.45) koristi ključnu riječ `field`:
> ```csharp
> public record Ispit(string Predmet, int Bodovi)
> {
>     public int Bodovi
>     {
>         get;
>         init => field = Provjeri(value);   // za with i inicijalizator
>     } = Provjeri(Bodovi);                  // za konstruktor
>
>     /// <summary>Vraća bodove ako su u opsegu 0-100.</summary>
>     /// <exception cref="ArgumentOutOfRangeException">Bodovi su izvan opsega 0-100.</exception>
>     private static int Provjeri(int b) =>
>         b is >= 0 and <= 100
>             ? b
>             : throw new ArgumentOutOfRangeException(nameof(Bodovi), b, "Bodovi moraju biti 0-100.");
> }
> ```
> Tako napisano je i u [Zapisi/Program.cs](Zapisi/Program.cs): `ispit with { Bodovi = 120 }` baca izuzetak.

### Isprobajmo zajedno

> [!TIP]
> **Isprobajmo zajedno:** napišite zapis `Knjiga(string Naslov, string Autor, int Godina)` i napravite dvije knjige sa istim podacima. Ispišite prvu knjigu, `k1 == k2` i `ReferenceEquals(k1, k2)`. Zatim zapis zamijenite klasom sa istim konstruktorom i svojstvima `{ get; set; }` i pokrenite ponovo. Šta se promijenilo? Na kraju u obje verzije pokušajte `k1.Godina = 2025;`.

> [!check]- Odgovor
> ```csharp
> var k1 = new Knjiga("Na Drini ćuprija", "Ivo Andrić", 1945);
> var k2 = new Knjiga("Na Drini ćuprija", "Ivo Andrić", 1945);
> Console.WriteLine(k1);
> Console.WriteLine(k1 == k2);
> Console.WriteLine(ReferenceEquals(k1, k2));
>
> record Knjiga(string Naslov, string Autor, int Godina);
>
> // druga verzija:
> // class Knjiga(string naslov, string autor, int godina)
> // {
> //     public string Naslov { get; set; } = naslov;
> //     public string Autor { get; set; } = autor;
> //     public int Godina { get; set; } = godina;
> // }
> ```
> Sa `record` se ispisuje `Knjiga { Naslov = Na Drini ćuprija, Autor = Ivo Andrić, Godina = 1945 }`, `True`, `False`: dva objekta, iste vrijednosti. Sa `class` se ispisuje samo `Knjiga` (naslijeđeni `ToString`), pa `False`, `False`, jer `==` za klasu poredi reference. `k1.Godina = 2025;` za zapis daje grešku CS8852 (svojstvo je `init`), a za klasu prolazi.

> [!TIP]
> **Isprobajmo zajedno:** prije pokretanja pogodite šta ispisuju ova dva reda, pa provjerite:
> ```csharp
> Console.WriteLine(new Dosije("Ajna", [8, 9]) == new Dosije("Ajna", [8, 9]));
> var d1 = new Dosije("Ajna", [8, 9]);
> Console.WriteLine(d1 == d1 with { });
>
> record Dosije(string Ime, List<int> Ocjene);
> ```

> [!check]- Odgovor
> `False`, pa `True`. U prvom redu svaki zapis ima **svoju** listu, a liste se porede po referenci, pa zapisi nisu jednaki iako je sadržaj isti. U drugom redu `with { }` kopira referencu na **istu** listu, pa su sva svojstva jednaka.

---

## 4. Prepoznavanje obrazaca

_Knjiga: odjeljak 8.7, str. 351-361. Kod: [Obrasci](Obrasci/Program.cs)._

Obrazac (pattern) provjerava da li vrijednost ima određeni oblik i usput izdvaja njene dijelove. Obrasce pišemo na tri mjesta: `x is obrazac`, izraz `switch` i naredba `switch` (`case obrazac when uslov:`).

| Obrazac | Primjer | Značenje |
| ------- | ------- | -------- |
| tip / deklaracija | `o is int`, `o is int n` | vrijednost je tog tipa (+ nova varijabla) |
| konstanta | `o is 42`, `o is null` | jednakost sa konstantom |
| relacijski | `n is > 100` | poređenje sa konstantom |
| logički | `n is >= 1 and <= 9`, `not null` | `and`, `or`, `not` |
| svojstvo | `s is { Adresa.Grad: "Zenica" }` | obrazac nad svojstvom |
| pozicijski | `t is (0, _)` | preko `Deconstruct` ili n-torke |
| `var` | `var x when x > 5` | uvijek se poklapa, uvodi varijablu |
| odbacivanje | `_ => ...` | sve ostalo |
| lista | `niz is [1, .., var zadnji]` | oblik niza ili liste |

### 4.1 Tip, konstanta, relacijski i logički obrasci

```csharp
static string Opisi(object? o) => o switch
{
    null => "null",
    int broj => $"cijeli broj {broj}",                 // deklaracija
    string { Length: > 3 } s => $"dugačak string {s}", // tip + svojstvo
    string s => $"kratak string {s}",
    double => "neki double",                           // samo tip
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
```

- Grane se provjeravaju **redom, odozgo nadolje**. Zato je `>= 85` dovoljno: vrijednosti `>= 95` je već uhvatila prethodna grana.
- Obrazac tipa **nikad** se ne poklapa sa `null`. `if (o is string s)` je sigurnija zamjena za `as` + provjeru `!= null`.
- Relacijski operator je `>=`, a ne `=>` (u 1. izdanju je odštampano pogrešno).

> [!warning]
> **Prioritet:** `not` veže jače od `and`, a `and` jače od `or`.
> ```csharp
> int x = 6;
> Console.WriteLine(x is not (5 or 6));   // False: "nije ni 5 ni 6"
> Console.WriteLine(x is not 5 or 6);     // True:  "(nije 5) ili 6"
> ```
> Kompajler za drugi red javlja upozorenje CS9336 (suvišan obrazac): `or 6` ništa ne mijenja, jer je 6 već "nije 5". Upozorenje je ovdje namjerno.

### 4.2 Obrasci svojstva

U vitičastim zagradama navodimo `Svojstvo: obrazac`. Od C# 10 ugniježđeno svojstvo pišemo kao put (`Adresa.Grad`), a obrazac usput provjerava da `Adresa` nije `null`:

```csharp
record Adresa(string Grad, string PostanskiBroj);
record Student(string Ime, Adresa? Adresa, double Prosjek);

string dom = s is { Adresa.Grad: not "Zenica", Prosjek: >= 7.5 } ? "pravo na dom" : "-";
```

```
Ajna   iz Zenice: da, -
Tarik  iz Zenice: ne, pravo na dom
Emina  iz Zenice: ne, -
```

Emina nema adresu (`null`), pa se obrazac ne poklapa, bez `NullReferenceException`. Prazan obrazac `{ }` znači "bilo šta što nije `null`".

### 4.3 Pozicijski obrazac

Rastavlja vrijednost po pozicijama (zapis ima `Deconstruct`, n-torka ima elemente). Tako u jednom `switch` provjeravamo dvije vrijednosti odjednom:

```csharp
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
```

### 4.4 Obrasci liste (C# 11)

Rade nad nizovima i listama. `..` pokriva nula ili više elemenata (najviše jedan `..` po obrascu):

```csharp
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
```

`when` nije obrazac nego dodatni uslov, pa se u njemu smije pozvati metoda (`int.TryParse`), što obrasci ne dozvoljavaju.

> [!question]- Pitanje 3
> Šta vraća `Izvrsi(["ocjena", "PF-1"])`, a šta `Izvrsi(["ocjena", "PF-1", "sedam"])`?

> [!check]- Odgovor
> Oba vraćaju `"Ocjena mora biti broj od 5 do 10."`. Prvi niz ima samo dva elementa, pa obrazac sa tri elementa ne odgovara. Drugi ima tri, ali `when` vraća `false` (`TryParse` ne uspije). U oba slučaja sljedeća grana `["ocjena", ..]` se poklapa.

### Isprobajmo zajedno

> [!TIP]
> **Isprobajmo zajedno:** napišite metodu `string Vrijeme(int stepeni)` koja izrazom `switch` sa relacijskim obrascima vraća `"led"` ispod 0, `"hladno"` do 15, `"ugodno"` do 25 i `"vruće"` iznad toga. Ispišite rezultat za -5, 10, 20 i 30. Zatim zamijenite mjesta prve dvije grane i pokrenite `dotnet build`. Koju grešku javlja kompajler? Vratite grane i obrišite granu `_`. Šta javlja sada i šta se desi pri pozivu `Vrijeme(30)`?

> [!check]- Odgovor
> ```csharp
> foreach (int t in new[] { -5, 10, 20, 30 })
>     Console.WriteLine($"{t}: {Vrijeme(t)}");
>
> static string Vrijeme(int stepeni) => stepeni switch
> {
>     < 0 => "led",
>     <= 15 => "hladno",
>     <= 25 => "ugodno",
>     _ => "vruće",
> };
> ```
> Ispis: `-5: led`, `10: hladno`, `20: ugodno`, `30: vruće`. Grane se provjeravaju redom, pa svaka smije provjeravati samo gornju granicu. Kad `<= 15` dođe prva, ona "pojede" i sve negativne brojeve, pa kompajler za `< 0` javlja grešku CS8510 (grana je već obrađena prethodnom). Bez `_` izraz nije iscrpan: kompajler daje upozorenje CS8509, a za 30 se pri izvršavanju baca `SwitchExpressionException`.

> [!TIP]
> **Isprobajmo zajedno:** napišite zapise `Grad(string Naziv, int Stanovnika)` i `Firma(string Naziv, Grad? Sjediste)` i napravite tri firme: jednu sa sjedištem u Sarajevu (275 000 stanovnika), jednu u Kaknju (37 000) i jednu bez sjedišta (`null`). Obrascem svojstva za svaku firmu ispišite da li je iz grada sa više od 100 000 stanovnika. Zatim obrazac zamijenite "klasičnim" uslovom `f.Sjediste.Stanovnika > 100_000`. Šta javlja `dotnet build`, a šta se desi pri pokretanju?

> [!check]- Odgovor
> ```csharp
> Firma[] firme =
> [
>     new("Alfa", new Grad("Sarajevo", 275_000)),
>     new("Beta", new Grad("Kakanj", 37_000)),
>     new("Gama", null),
> ];
>
> foreach (Firma f in firme)
> {
>     bool velikiGrad = f is { Sjediste.Stanovnika: > 100_000 };
>     Console.WriteLine($"{f.Naziv}: {velikiGrad}");
> }
>
> record Grad(string Naziv, int Stanovnika);
> record Firma(string Naziv, Grad? Sjediste);
> ```
> Ispis: `Alfa: True`, `Beta: False`, `Gama: False`. Sa "klasičnim" uslovom kompajler javlja upozorenje CS8602 (`Dereference of a possibly null reference`), jer je `Sjediste` tipa `Grad?`. Program se prevede, ali za firmu `Gama` baca `NullReferenceException`. Ispravna "klasična" verzija je `f.Sjediste?.Stanovnika > 100_000`, a obrazac svojstva tu provjeru radi sam.

> [!TIP]
> **Isprobajmo zajedno:** napišite metodu `string Opisi(int[] niz)` koja izrazom `switch` sa obrascima liste vraća `"prazan"` za prazan niz, `"samo X"` za niz od jednog elementa, `"počinje nulom"` ako je prvi element 0, a inače `"PRVI..ZADNJI"`. Ispišite rezultat za `[]`, `[7]`, `[0, 4, 2]` i `[3, 1, 9]`. Treba li vam grana `_`? Zatim pokušajte obrascem `[.., 2, ..]` provjeriti da li niz sadrži 2 i pokrenite `dotnet build`.

> [!check]- Odgovor
> ```csharp
> int[][] nizovi = [[], [7], [0, 4, 2], [3, 1, 9]];
> foreach (int[] n in nizovi)
>     Console.WriteLine(Opisi(n));
>
> static string Opisi(int[] niz) => niz switch
> {
>     [] => "prazan",
>     [var x] => $"samo {x}",
>     [0, ..] => "počinje nulom",
>     [var prvi, .., var zadnji] => $"{prvi}..{zadnji}",
> };
> ```
> - Ispis: `prazan`, `samo 7`, `počinje nulom`, `3..9`.
> - Grana `_` nije potrebna: prazan niz, niz od jednog elementa i niz od dva ili više elemenata pokrivaju sve dužine, pa je izraz iscrpan. Niz `[0]` daje `"samo 0"`, jer se grane provjeravaju redom.
> - `[.., 2, ..]`: greška CS8980. Dozvoljen je samo jedan `..` po obrascu liste, jer bi sa dva bilo nejasno koliko elemenata pokriva koji. Za "sadrži 2" koristimo `niz.Contains(2)`.

---

## 5. Kolekcije

_Knjiga: poglavlje 10, str. 434-478. Kod: [Kolekcije](Kolekcije/Program.cs)._

Niz ima fiksnu veličinu i nudi samo indeksiranje. Kolekcija sama upravlja memorijom i već ima operacije za dodavanje, traženje i brisanje. Generičke kolekcije su u `System.Collections.Generic`, koji je uključen implicitno.

Sve kolekcije dijele interfejse: na vrhu je `IEnumerable<T>` (samo obilazak, `foreach`), ispod njega `ICollection<T>` (`Count`, `Add`, `Remove`, `Contains`), pa `IList<T>` (indeks), `IDictionary<TKey, TValue>` i `ISet<T>`. Zato metoda sa parametrom `IEnumerable<int>` radi i za niz, i za listu, i za skup.

> [!TIP]
> Za parametar metode koristimo **najopštiji** interfejs koji je dovoljan: `IEnumerable<T>` ako samo obilazimo, `IReadOnlyList<T>` ako treba indeks, a `List<T>` tek ako zaista mijenjamo kolekciju.

**Koliko koja operacija košta** (knjiga, tabela 10.2, skraćeno):

| Kolekcija | Dodaj | Pristup po indeksu | Traži vrijednost | Redoslijed pri obilasku |
| --------- | ----- | ------------------ | ---------------- | ----------------------- |
| `List<T>` | O(1)* na kraj, O(n) u sredinu | O(1) | O(n) | redoslijed dodavanja |
| `Dictionary<K,V>` | O(1)* | - | O(1) po ključu | nije definisan |
| `HashSet<T>` | O(1)* | - | O(1) | nije definisan |
| `SortedSet<T>` | O(log n) | - | O(log n) | sortiran |
| `Queue<T>` | O(1)* | - | O(n) | FIFO |
| `Stack<T>` | O(1)* | - | O(n) | LIFO |

\* amortizovano: povremeno se interni niz povećava i kopira (O(n)), ali je prosječna cijena konstantna.

### 5.1 `List<T>`

```csharp
List<string> predmeti = ["Matematika", "Fizika", "Programiranje"];
predmeti.Add("Baze podataka");                // na kraj
predmeti.Insert(1, "Diskretna matematika");   // na indeks 1, ostali se pomjeraju
predmeti.Remove("Fizika");                    // prvo pojavljivanje, vraća bool
Console.WriteLine(predmeti.IndexOf("Programiranje"));   // 2 (ili -1 ako nema)
```

**`Count` i `Capacity`.** `Count` je broj elemenata, a `Capacity` veličina internog niza. Kad se niz napuni, lista napravi dvostruko veći i kopira sadržaj:

```
Count = 1, Capacity = 4
Count = 4, Capacity = 4
Count = 5, Capacity = 8
```

Ako unaprijed znamo broj elemenata, zadajemo ga konstruktoru: `new List<int>(100)`.

**Pretraga i sortiranje** uz lambde sa vježbe 09:

```csharp
Student? odlican = studenti.Find(s => s.Prosjek > 9.0);     // null ako nema
bool ima = studenti.Exists(s => s.Prosjek < 7.0);
int uklonjeno = ocjene.RemoveAll(o => o == 5);               // vraća broj uklonjenih
studenti.Sort((a, b) => b.Prosjek.CompareTo(a.Prosjek));     // opadajuće po prosjeku
```

> [!warning]
> **Kolekcija se ne mijenja dok se obilazi.** `Add` ili `Remove` unutar `foreach` nad istom listom baca `InvalidOperationException` ("Collection was modified"). Rješenja: `RemoveAll` sa uslovom, `for` petlja unazad, ili obilazak kopije (`foreach (var x in lista.ToList())`).

### 5.2 `Dictionary<TKey, TValue>`

Rječnik čuva parove ključ-vrijednost i nalazi vrijednost po ključu u prosječno O(1). Iznutra je heš tabela: `GetHashCode()` ključa određuje kantu, a `Equals` razlikuje elemente u kanti.

```csharp
var poeni = new Dictionary<string, int>
{
    ["Amina"] = 92,
    ["Tarik"] = 74,
};
```

| Operacija | Ključ ne postoji | Ključ postoji |
| --------- | ---------------- | ------------- |
| `d[k] = v` | dodaje | tiho prepisuje |
| `d.Add(k, v)` | dodaje | `ArgumentException` |
| `d.TryAdd(k, v)` | dodaje, vraća `true` | ništa ne mijenja, vraća `false` |
| čitanje `d[k]` | `KeyNotFoundException` | vraća vrijednost |
| `d.TryGetValue(k, out v)` | `false` | `true` i vrijednost u `v` |
| `d.GetValueOrDefault(k, z)` | `z` | vrijednost |

```csharp
if (poeni.TryGetValue("Tarik", out int tarik))
    Console.WriteLine($"Tarik ima {tarik} bodova.");

foreach (var (ime, b) in poeni)   // KeyValuePair se dekonstruiše
    Console.WriteLine($"{ime} -> {b}");
```

> [!warning]
> `if (d.ContainsKey(k)) x = d[k];` traži ključ **dva puta**. Pišemo `if (d.TryGetValue(k, out var x))`. Redoslijed pri obilasku rječnika **nije definisan**: ne oslanjajte se na to da su elementi u redoslijedu dodavanja.

**Grupisanje** je najčešća upotreba rječnika: za svaki ključ čuvamo listu.

```csharp
var poPredmetu = new Dictionary<string, List<int>>();

void DodajOcjenu(string predmet, int ocjena)
{
    if (!poPredmetu.TryGetValue(predmet, out List<int>? lista))
    {
        lista = [];
        poPredmetu[predmet] = lista;
    }
    lista.Add(ocjena);
}
```

**Vlastiti tip kao ključ** mora imati ispravne `Equals` i `GetHashCode`, i ne smije se mijenjati nakon dodavanja. Zapis to već ima (pitanje 2):

```csharp
record Indeks(int Godina, int Broj);

var upisani = new Dictionary<Indeks, string> { [new Indeks(2024, 16)] = "Tarik" };
Console.WriteLine(upisani[new Indeks(2024, 16)]);   // Tarik: drugi objekat, isti podaci
```

### 5.3 `HashSet<T>`

Skup bez duplikata i bez indeksa, iznutra heš tabela. `Add` vraća `bool`, pa jednim pozivom i dodajemo i provjeravamo duplikat:

```csharp
HashSet<string> prijavljeni = [];
Console.WriteLine(prijavljeni.Add("Amina"));   // True
Console.WriteLine(prijavljeni.Add("Amina"));   // False: već postoji
```

Skupovne operacije **mijenjaju skup** nad kojim su pozvane, pa prvo pravimo kopiju:

```csharp
HashSet<string> oop = ["Amina", "Tarik", "Lejla", "Emir"];
HashSet<string> baze = ["Lejla", "Emir", "Selma"];

var oba = new HashSet<string>(oop);
oba.IntersectWith(baze);        // presjek: Lejla, Emir
var samoOop = new HashSet<string>(oop);
samoOop.ExceptWith(baze);       // razlika: Amina, Tarik
```

Ostale: `UnionWith` (unija), `SymmetricExceptWith` (tačno u jednom), `IsSubsetOf`, `Overlaps`, `SetEquals`. Kad treba i jedinstvenost i sortiran poredak, koristimo `SortedSet<T>`.

### 5.4 `Queue<T>` i `Stack<T>`

Pristup je namjerno ograničen na jedan kraj:

| | `Queue<T>` (red, FIFO) | `Stack<T>` (stek, LIFO) |
| --- | --- | --- |
| dodaj | `Enqueue` (na kraj) | `Push` (na vrh) |
| uzmi | `Dequeue` (s početka) | `Pop` (s vrha) |
| pogledaj | `Peek` | `Peek` |
| sigurno uzmi | `TryDequeue` | `TryPop` |
| primjena | šalter, obrada zahtjeva redom | poništavanje (undo), zagrade, postfiksni izrazi |

```csharp
Queue<string> salter = new();
salter.Enqueue("Ajna");
salter.Enqueue("Sajra");
while (salter.TryDequeue(out string? naRedu))   // uobičajen obrazac za pražnjenje reda
    Console.WriteLine($"Uslužen: {naRedu}");

Stack<string> historija = new();
historija.Push("Upisana ocjena 9");
historija.Push("Ispravljena ocjena na 10");
Console.WriteLine($"Poništeno: {historija.Pop()}");   // posljednja radnja
```

`Dequeue`, `Pop` i `Peek` nad **praznom** kolekcijom bacaju `InvalidOperationException`. Zato postoje `Try...` verzije, isti obrazac kao `int.TryParse` sa vježbe 10.

### 5.5 Koju kolekciju izabrati

Tri pitanja (knjiga, odjeljak 10.15): kako pristupam elementima (po indeksu, po ključu, samo redom)? Je li važan poredak? Šta se dešava najčešće (dodavanje, traženje, brisanje)?

| Potreba | Kolekcija |
| ------- | --------- |
| niz vrijednosti koje se dodaju i čitaju po indeksu | `List<T>` |
| fiksan broj elemenata, poznat unaprijed | `T[]` |
| traženje vrijednosti po ključu | `Dictionary<TKey, TValue>` |
| samo jedinstvene vrijednosti | `HashSet<T>` |
| jedinstvene vrijednosti u sortiranom poretku | `SortedSet<T>` |
| obrada onim redom kojim je stiglo | `Queue<T>` |
| obrada od posljednjeg ka prvom | `Stack<T>` |
| obrada po važnosti | `PriorityQueue<TElement, TPriority>` |
| javni povratni tip koji se ne smije mijenjati | `IReadOnlyList<T>` |

> [!TIP]
> Biramo po **značenju**, pa tek onda po brzini. Kad čitalac vidi `Queue<T>`, odmah zna da se obrada odvija redom dolaska. Listom bismo postigli isto, ali bi namjera bila skrivena.

> [!question]- Pitanje 4
> Koju kolekciju biste izabrali za: (a) evidenciju studenata po broju indeksa, (b) listu čekanja za konsultacije, (c) spisak predmeta koje je student položio, bez ponavljanja, (d) dugme "Poništi" u editoru?

> [!check]- Odgovor
> (a) `Dictionary<Indeks, Student>`: traženje po ključu u O(1). (b) `Queue<T>`: ko prvi dođe, prvi je na redu. (c) `HashSet<string>`: nema duplikata, `Add` vraća `false` za već položen predmet. (d) `Stack<T>`: poništava se posljednja radnja.

> [!example]- Za one koji žele više: enkapsulacija kolekcije
> Ako klasa javno vrati svoju internu listu, svako je može mijenjati mimo pravila klase. Rješenje je vratiti pogled samo za čitanje (knjiga, odjeljak 10.11.2):
> ```csharp
> class Grupa
> {
>     private readonly List<string> _studenti = [];
>
>     public IReadOnlyList<string> Studenti => _studenti.AsReadOnly();
>
>     public void Upisi(string ime)
>     {
>         if (!_studenti.Contains(ime))
>             _studenti.Add(ime);
>     }
> }
> ```
> `grupa.Studenti.Add("Uljez")` se ne kompajlira. Pogled je "živ": prati izmjene originalne liste.

> [!example]- Za one koji žele više: `PriorityQueue` i `SortedSet`
> ```csharp
> PriorityQueue<string, int> hitni = new();
> hitni.Enqueue("Redovna ovjera semestra", 5);
> hitni.Enqueue("Žalba na ocjenu (rok ističe danas)", 1);
> Console.WriteLine(hitni.Dequeue());   // najmanji prioritet ide prvi: žalba
>
> SortedSet<int> bodovi = [88, 48, 95, 63, 88];
> Console.WriteLine(string.Join(", ", bodovi));          // 48, 63, 88, 95
> Console.WriteLine(string.Join(", ", bodovi.GetViewBetween(55, 90)));   // 63, 88
> ```

### Isprobajmo zajedno

> [!TIP]
> **Isprobajmo zajedno:** umotajte kod u `try`/`catch` i u `catch` bloku ispišite izuzetak i listu. Koliko petica je uklonjeno?
> ```csharp
> List<int> ocjene = [8, 5, 9, 5, 10];
> foreach (int o in ocjene)
>     if (o == 5)
>         ocjene.Remove(o);
> ```
> Zatim petlju zamijenite jednim pozivom `RemoveAll`.

> [!check]- Odgovor
> Baca se `InvalidOperationException: Collection was modified; enumeration operation may not execute.`, a lista je `8, 9, 5, 10`: prva petica je uklonjena, a izuzetak nastaje tek kad petlja pokuša preći na sljedeći element. Kolekcija je ostala **napola izmijenjena**, što je gore od same greške. Ispravno: `ocjene.RemoveAll(o => o == 5);`.

> [!TIP]
> **Isprobajmo zajedno:** dat je rječnik:
> ```csharp
> var poeni = new Dictionary<string, int> { ["Amina"] = 92, ["Tarik"] = 74 };
> ```
> Izvršite redom ova četiri reda, svaki u svom `try` bloku, i u `catch` ispišite tip i poruku izuzetka:
> ```csharp
> poeni["Amina"] = 50;
> poeni.Add("Amina", 60);
> Console.WriteLine(poeni["Lejla"]);
> Console.WriteLine($"{poeni.TryAdd("Amina", 70)} {poeni["Amina"]}");
> ```

> [!check]- Odgovor
> ```
> (bez ispisa: Amina sada ima 50)
> ArgumentException: An item with the same key has already been added. Key: Amina
> KeyNotFoundException: The given key 'Lejla' was not present in the dictionary.
> False 50
> ```
> Indekser tiho prepisuje, `Add` odbija duplikat izuzetkom, čitanje nepostojećeg ključa baca izuzetak, a `TryAdd` vraća `false` i ne mijenja ništa (tabela iznad).

> [!TIP]
> **Isprobajmo zajedno:** koliko elemenata ima svaki skup?
> ```csharp
> HashSet<Indeks> zapisi = [new(2024, 16), new(2024, 16)];
> HashSet<KlasaIndeks> klase = [new(2024, 16), new(2024, 16)];
> Console.WriteLine($"{zapisi.Count} {klase.Count}");
>
> record Indeks(int Godina, int Broj);
> class KlasaIndeks(int godina, int broj)
> {
>     public int Godina => godina;
>     public int Broj => broj;
> }
> ```

> [!check]- Odgovor
> `1 2`. Skup prepoznaje duplikat preko `GetHashCode` i `Equals`. Zapis ih generiše po vrijednostima, a klasa nasljeđuje verzije iz `object`, koje porede reference, pa su za skup to dva različita objekta. Na ovome počiva i zadatak 6.

> [!TIP]
> **Isprobajmo zajedno:** stavite `"A"`, `"B"` i `"C"` istim redom u jedan `Queue<string>` i jedan `Stack<string>`. Šta ispisuju `string.Join(" ", red)`, `string.Join(" ", stek)` i `Peek()` za oba? Je li se `Count` promijenio nakon `Peek()`?

> [!check]- Odgovor
> Red ispisuje `A B C`, a stek `C B A`: `foreach` (pa i `string.Join`) obilazi elemente onim redom kojim bi izlazili. `Peek()` vraća `A` za red i `C` za stek. Oba `Count` su i dalje 3, jer `Peek` samo gleda, a `Dequeue`/`Pop` uklanjaju.

---

## 6. Zadatak: evidencija ispita

Spojite sve četiri teme današnje vježbe. Dat je niz linija oblika `"Ime;Predmet;Bodovi"`:

```csharp
string[] linije =
[
    "Ajna;OOP;87", "Tarik;OOP;48", "Ajna;Matematika;71", "Lejla;OOP;96",
    "Tarik;Matematika;66", "Ajna;OOP;87", "Lejla;Matematika;52", "Emir;OOP", "Emir;OOP;sto",
];
```

1. Napišite zapis `Prijava(string Student, string Predmet, int Bodovi)` sa svojstvom `Ocjena` (izraz `switch` sa relacijskim obrascima, kao u 3.2).
2. Učitajte linije u `HashSet<Prijava>`. Liniju rastavite sa `Split(';')` i provjerite **obrascem liste** da ima tačno tri dijela, a bodove sa `int.TryParse`. Neispravne linije i duplikate ispišite.
3. Grupišite prijave po studentu u `Dictionary<string, List<Prijava>>`.
4. Napišite metodu koja za listu prijava vraća n-torku `(double Prosjek, int Polozeno)` i ispišite je za svakog studenta.
5. Pomoću obrasca svojstva i `IntersectWith` ispišite ko je položio **oba** predmeta.

> [!check]- Rješenje
> Vidi [Evidencija/Program.cs](Evidencija/Program.cs). Ključni dijelovi:
> ```csharp
> HashSet<Prijava> prijave = [];
> foreach (string linija in linije)
> {
>     if (linija.Split(';') is [var ime, var predmet, var tekst] && int.TryParse(tekst, out int bodovi))
>     {
>         if (!prijave.Add(new Prijava(ime, predmet, bodovi)))
>             Console.WriteLine($"Duplikat: {linija}");
>     }
>     else
>     {
>         Console.WriteLine($"Preskočena linija: {linija}");
>     }
> }
>
> foreach (Prijava p in prijave)
> {
>     if (p is { Predmet: "OOP", Ocjena: > 5 }) polozioOop.Add(p.Student);
>     if (p is { Predmet: "Matematika", Ocjena: > 5 }) polozioMat.Add(p.Student);
> }
> polozioOop.IntersectWith(polozioMat);
> ```
> Ispis:
> ```
> Duplikat: Ajna;OOP;87
> Preskočena linija: Emir;OOP
> Preskočena linija: Emir;OOP;sto
>
> Ajna   prosjek ocjena 8.00, položeno 2/2
> Tarik  prosjek ocjena 6.00, položeno 1/2
> Lejla  prosjek ocjena 7.50, položeno 1/2
>
> Položili oba predmeta: Ajna
> ```
> Duplikat se otkriva sam od sebe: `Prijava` je zapis, pa dvije prijave sa istim podacima imaju isti `GetHashCode` i `Equals` vraća `true`. Da je `Prijava` obična klasa, `Add` bi vratio `true` i duplikat bi ušao u skup.

---

## Zadatak za samostalni rad: postfiksni kalkulator

(Knjiga, zadatak 10.5.) Napišite metodu `double Izracunaj(string izraz)` koja stekom računa izraz u postfiksnom (obrnutom poljskom) zapisu, npr. `"5 1 2 + 4 * + 3 -"`. Broj se gura na stek, a operator skida dva broja sa vrha i rezultat vraća na stek. Za nepoznat znak, operator bez dva operanda i nepotpun izraz bacite `ArgumentException`.

> [!check]- Rješenje
> Vidi [Postfiks/Program.cs](Postfiks/Program.cs).
> ```csharp
> /// <summary>Računa izraz u postfiksnom zapisu, npr. <c>"5 1 2 + 4 * + 3 -"</c>.</summary>
> /// <exception cref="ArgumentException">Izraz sadrži nepoznat znak, operator bez dva operanda ili je nepotpun.</exception>
> static double Izracunaj(string izraz)
> {
>     Stack<double> stek = new();
>
>     foreach (string dio in izraz.Split(' ', StringSplitOptions.RemoveEmptyEntries))
>     {
>         if (double.TryParse(dio, NumberStyles.Float, CultureInfo.InvariantCulture, out double broj))
>         {
>             stek.Push(broj);
>             continue;
>         }
>
>         if (!stek.TryPop(out double b) || !stek.TryPop(out double a))
>             throw new ArgumentException($"Operator '{dio}' nema dva operanda.");
>
>         stek.Push(dio switch
>         {
>             "+" => a + b,
>             "-" => a - b,
>             "*" => a * b,
>             "/" => a / b,
>             _ => throw new ArgumentException($"Nepoznat znak '{dio}'."),
>         });
>     }
>
>     return stek is { Count: 1 }
>         ? stek.Pop()
>         : throw new ArgumentException("Izraz nije potpun.");
> }
> ```
> ```
> 5 1 2 + 4 * + 3 -    = 14
> 2 3 4 * +            = 14
> 10 2 /               = 5
> 1 +                  : Operator '+' nema dva operanda.
> 3 4 %                : Nepoznat znak '%'.
> ```
> Prvo se skida `b`, pa `a`: za `10 2 /` na vrhu je 2, a računamo `10 / 2`. `CultureInfo.InvariantCulture` osigurava da se `2.5` čita isto na svakom računaru.

> [!question]- Dodatak
> (Knjiga, zadatak 10.2.) Za string riječi razdvojenih razmacima izbrojte koliko se puta koja riječ pojavljuje, bez obzira na velika i mala slova. Koristite `Dictionary<string, int>` sa `StringComparer.OrdinalIgnoreCase` i `GetValueOrDefault`.

> [!check]- Rješenje
> ```csharp
> var brojac = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
> foreach (string rijec in tekst.Split(' ', StringSplitOptions.RemoveEmptyEntries))
>     brojac[rijec] = brojac.GetValueOrDefault(rijec) + 1;
> ```
> Poredilac u konstruktoru čini da su `"OOP"` i `"oop"` isti ključ. Sortiranje rezultata po broju pojavljivanja radimo sa LINQ-om na sljedećoj vježbi.

---

## Pitanja za provjeru

1. Šta ispisuje `Console.WriteLine((a: 1, b: 2) == (x: 1, y: 2));` i zašto?
2. Koje članove kompajler generiše za `public record Student(string Ime, string Indeks);`?
3. Zašto `ajna with { }` nije potpuno nezavisna kopija ako zapis sadrži `List<int>`?
4. Koja je razlika između `x is not (5 or 6)` i `x is not 5 or 6`?
5. Zašto u izrazu `switch` za ocjene grana `_ => 5` ide na kraj? Šta ako je izostavimo?
6. Koja je razlika između `Count` i `Capacity` kod `List<T>`?
7. Uporedite `d[k] = v`, `d.Add(k, v)` i `d.TryAdd(k, v)` kada ključ već postoji.
8. Šta vraća `HashSet<T>.Add` i zašto je to korisno?
9. Šta se desi pri `Dequeue` nad praznim redom i kako to izbjeći?

> [!check]- Odgovori
> 1. `True`. N-torke se porede element po element, a imena elemenata postoje samo za kompajler i ne porede se. Kompajler uz to javlja upozorenje CS8383 da su imena `x` i `y` zanemarena.
> 2. Primarni konstruktor, `init` svojstva `Ime` i `Indeks`, `Equals`, `GetHashCode`, `==`, `!=`, `ToString`, `Deconstruct` i zaštićeni konstruktor kopije (za `with`).
> 3. `with` je plitka kopija: kopira se referenca na listu, pa obje instance dijele istu listu. Za nezavisnu kopiju: `ajna with { Ocjene = [.. ajna.Ocjene] }`.
> 4. Prvo znači "nije ni 5 ni 6". Drugo se čita kao `(not 5) or 6` jer `not` veže jače od `or`, pa je tačno za sve osim 5.
> 5. Grane se provjeravaju redom, a `_` se poklapa sa svime, pa bi grane iza njega bile nedostižne. Bez nje izraz nije iscrpan: upozorenje CS8509 i `SwitchExpressionException` pri izvršavanju za nepokrivenu vrijednost.
> 6. `Count` je broj elemenata, `Capacity` veličina internog niza. Kad se `Capacity` popuni, lista pravi dvostruko veći niz i kopira elemente.
> 7. Indekser tiho prepisuje vrijednost, `Add` baca `ArgumentException`, a `TryAdd` vraća `false` i ništa ne mijenja.
> 8. `true` ako je element dodan, `false` ako je već postojao. Tako jednim pozivom i dodajemo i otkrivamo duplikat.
> 9. Baca se `InvalidOperationException` ("Queue empty"). Koristimo `TryDequeue` ili prije provjerimo `Count > 0`.

## Izvori

- Dželihodžić, Hadžajlić, Tabak - _Objektno-orijentisano programiranje u C#_, poglavlja 8 i 10 (2. izdanje)
- Tuple types: https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/builtin-types/value-tuples
- Records: https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/builtin-types/record
- Pattern matching: https://learn.microsoft.com/en-us/dotnet/csharp/fundamentals/functional/pattern-matching
- Patterns (language reference): https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/operators/patterns
- Collections: https://learn.microsoft.com/en-us/dotnet/standard/collections/
- Selecting a collection class: https://learn.microsoft.com/en-us/dotnet/standard/collections/selecting-a-collection-class

# 12 - LINQ i asinhrono programiranje

> Knjiga (2. izdanje): poglavlje 12, odjeljci 12.1-12.7 (str. 524-545); poglavlje 11, odjeljci 11.1-11.7 (str. 479-502). Prethodno: [11 - N-torke, zapisi, obrasci i kolekcije](../11-Vjezbe/11%20-%20N-torke,%20zapisi,%20obrasci%20i%20kolekcije.md). Sljedeće: [13 - EF Core, repozitorij i servis](../13-Vjezbe/13%20-%20EF%20Core,%20repozitorij%20i%20servis.md), gdje se isti LINQ upiti izvršavaju nad bazom.

> [!NOTE]
> **Cilj ove vježbe**
> Nakon ove vježbe trebali biste:
> 1. napisati isti LINQ upit u query i u method sintaksi,
> 2. objasniti odloženo izvršavanje i znati kada upit treba materijalizovati sa `ToList`,
> 3. koristiti operatore `Where`, `Select`, `OrderBy`, `GroupBy`, `Count`, `Average`, `MaxBy`, `Any` i `First`,
> 4. napisati `async` metodu koja vraća `Task<T>` i pokrenuti više takvih metoda uporedo sa `Task.WhenAll`,
> 5. otkazati asinhronu operaciju tokenom i uhvatiti izuzetak iz asinhronog koda.

Kod uz ovu vježbu: [Linq](Linq/Program.cs), [Prodavnica](Prodavnica/Program.cs) (rješenje zadatka 3), [Asinhrono](Asinhrono/Program.cs), [Preuzimanja](Preuzimanja/Program.cs) (rješenje zadatka 6), [Fajlovi](Fajlovi/Program.cs) (zadatak za samostalni rad). Pokrenite sa `dotnet run` iz foldera projekta.

> [!TIP]
> Ispisi u ovim bilješkama su sa računara podešenog na englesku kulturu, pa decimalni broj izgleda kao `80.7`, a poruke izuzetaka su na engleskom. Na računaru sa bosanskom kulturom (kao u knjizi) bit će `80,7`.

---

## 1. LINQ: upit nad kolekcijom

_Knjiga: odjeljci 12.1-12.3, str. 524-527. Kod: [Linq](Linq/Program.cs)._

Na prošloj vježbi smo grupisali prijave po studentu ručno: rječnik, `TryGetValue`, nova lista, `Add`. **LINQ** (Language Integrated Query) daje gotove operatore za filtriranje, sortiranje, grupisanje i brojanje, i to za svaku kolekciju koja implementira `IEnumerable<T>`.

Ništa od ovoga nije novo u jeziku. LINQ operatori su **metode proširenja** (vježba 10) nad `IEnumerable<T>`, a uslove im prosljeđujemo **lambda izrazima** (vježba 9). `System.Linq` je uključen implicitno.

U primjerima koristimo ovaj niz:

```csharp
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

record Student(string Ime, string Grad, int Bodovi);
```

### 1.1 Query i method sintaksa

```csharp
// Query sintaksa: podsjeća na SQL
var upitQuery =
    from s in studenti
    where s.Bodovi >= 55
    orderby s.Bodovi descending
    select s.Ime;

// Method sintaksa: lanac poziva metoda proširenja
var upitMethod = studenti
    .Where(s => s.Bodovi >= 55)
    .OrderByDescending(s => s.Bodovi)
    .Select(s => s.Ime);
```
```
Lejla, Emina, Ajna, Emir, Amar, Hana
Lejla, Emina, Ajna, Emir, Amar, Hana
```

Kompajler query sintaksu prevodi u method sintaksu, pa su to dva zapisa **istog** koda. U praksi se češće piše method sintaksa. Lanac čitajte odozgo nadolje kao recept: "uzmi studente, zadrži one sa 55 ili više bodova, sortiraj, uzmi ime".

### 1.2 Odloženo izvršavanje

Ovo je najvažnija stvar kod LINQ-a. **Upit nije rezultat, nego recept.** `Where(...)` ništa ne izvrši, nego vrati objekat koji zna *kako* da filtrira. Elementi se obrađuju tek kad upit **obiđemo** (`foreach`, `string.Join`) ili pozovemo operator koji vraća vrijednost ili kolekciju (`Count`, `First`, `ToList`).

Da to vidimo, ubacimo ispis u lambdu:

```csharp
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
```
```
Upit je definisan, ali nijedan element još nije provjeren.
[provjeravam 1] [provjeravam 2] [provjeravam 3] -> 3
[provjeravam 4] -> 4
[provjeravam 5] -> 5
[provjeravam 6] -> 6
[provjeravam 1] [provjeravam 2] [provjeravam 3] [provjeravam 4] [provjeravam 5] [provjeravam 6] Count() ponovo obilazi izvor: 4
```

1. Prvi red se ispisao **prije** ijedne provjere: definisanje upita ne radi ništa.
2. Elementi se obrađuju **jedan po jedan**, bez međuliste (kao `yield return`).
3. Upit vidi broj 6, dodan nakon definisanja, a `Count()` **ponovo** provjerava sve: svaki obilazak izvršava upit iznova.

Kada rezultat trebamo više puta, upit izvršimo jednom i spremimo ga: `List<int> rezultat = veciOdDva.ToList();`.

> [!warning]
> **Zamka zarobljene varijable.** Lambda zarobljava **varijablu**, a ne njenu vrijednost:
> ```csharp
> int faktor = 10;
> var pomnozeni = new[] { 1, 2, 3 }.Select(b => b * faktor);
> faktor = 20;
> Console.WriteLine(string.Join(", ", pomnozeni));   // 20, 40, 60
> ```

### Isprobajmo zajedno

> [!TIP]
> **Isprobajmo zajedno:** prije pokretanja pogodite šta ispisuju dva reda:
> ```csharp
> var lista = new List<int> { 1, 2, 3 };
> var upit = lista.Select(x => x * 2);
> lista.Add(4);
> Console.WriteLine(upit.Count());
> var kopija = upit.ToList();
> lista.Add(5);
> Console.WriteLine($"{upit.Count()} {kopija.Count}");
> ```

<details>
<summary>Odgovor</summary>

`4`, pa `5 4`. Upit se izvršava pri svakom `Count()`, pa vidi sve što je u listi u tom trenutku. `kopija` je napravljena kad je lista imala 4 elementa i kasnije se ne mijenja.

</details>

---

## 2. Najvažniji LINQ operatori

_Knjiga: odjeljci 12.4-12.6, str. 527-544. Kod: [Linq](Linq/Program.cs)._

Ne trebate pamtiti sve operatore (tabela 12.1 u knjizi). Na vježbi radimo one koji se koriste stalno, a ostali su u bloku na kraju odjeljka.

### 2.1 Filtriranje, projekcija i sortiranje

`Where` propušta elemente za koje lambda vrati `true`. `Select` svaki element pretvara u nešto drugo, često u **anonimni tip** (vježba 10):

```csharp
var pregled = studenti
    .Where(s => s.Grad == "Zenica")
    .Select(s => new { s.Ime, Polozio = s.Bodovi >= 55 });
foreach (var p in pregled)
{
    Console.WriteLine($"{p.Ime,-6} položio: {p.Polozio}");
}
```
```
Ajna   položio: True
Emina  položio: True
Amar   položio: True
```

`OrderBy` sortira po ključu, a `ThenBy` po drugom ključu kada je prvi jednak (ne pišite dva `OrderBy` zaredom, drugi poništi prvi). LINQ sortiranje **ne mijenja** original, za razliku od `List<T>.Sort`:

```csharp
foreach (var s in studenti.OrderBy(s => s.Grad).ThenByDescending(s => s.Bodovi))
{
    Console.WriteLine($"{s.Grad,-8} {s.Ime,-6} {s.Bodovi}");
}
```
```
Kakanj   Emir   71
Kakanj   Tarik  48
Travnik  Lejla  96
Travnik  Hana   55
Zenica   Emina  92
Zenica   Ajna   87
Zenica   Amar   63
```

### 2.2 Grupisanje

`GroupBy` dijeli sekvencu u grupe. Svaka grupa ima `Key` i ponaša se kao kolekcija, pa nad njom možemo pozvati `Count`, `Average` ili `Select`:

```csharp
foreach (var grupa in studenti.GroupBy(s => s.Grad).OrderBy(g => g.Key))
{
    Console.WriteLine($"{grupa.Key,-8} {grupa.Count()} stud., prosjek {grupa.Average(s => s.Bodovi):F1}: " +
                      string.Join(", ", grupa.Select(s => s.Ime)));
}
```
```
Kakanj   2 stud., prosjek 59.5: Tarik, Emir
Travnik  2 stud., prosjek 75.5: Lejla, Hana
Zenica   3 stud., prosjek 80.7: Ajna, Emina, Amar
```

Uporedite sa vježbom 11, gdje je grupisanje u `Dictionary<string, List<Prijava>>` trajalo osam redova.

### 2.3 Agregacija, kvantifikatori i dohvat elementa

Ovi operatori vraćaju **jednu vrijednost**, pa se upit izvršava odmah:

```csharp
Console.WriteLine($"Count: {studenti.Length}, položilo: {studenti.Count(s => s.Bodovi >= 55)}");
Console.WriteLine($"Sum: {studenti.Sum(s => s.Bodovi)}, Average: {studenti.Average(s => s.Bodovi):F2}");
Console.WriteLine($"Max: {studenti.Max(s => s.Bodovi)} (samo broj), MaxBy: {studenti.MaxBy(s => s.Bodovi)}");
Console.WriteLine($"Any < 50: {studenti.Any(s => s.Bodovi < 50)}, All >= 40: {studenti.All(s => s.Bodovi >= 40)}");

Student? izMostara = studenti.FirstOrDefault(s => s.Grad == "Mostar");
Console.WriteLine($"Iz Mostara: {izMostara?.Ime ?? "nema"}");
```
```
Count: 7, položilo: 6
Sum: 512, Average: 73.14
Max: 96 (samo broj), MaxBy: Student { Ime = Lejla, Grad = Travnik, Bodovi = 96 }
Any < 50: True, All >= 40: True
Iz Mostara: nema
```

- `Max` vraća najveću **vrijednost**, a `MaxBy` **element** sa najvećom vrijednošću.
- Za "ima li ijedan" pišite `Any()`, a ne `Count() > 0`: `Any` staje na prvom elementu.

| Operator           | Nema elementa                 | Više elemenata                |
| ------------------ | ----------------------------- | ----------------------------- |
| `First`            | `InvalidOperationException`   | vraća prvi                    |
| `FirstOrDefault`   | `default` (`null`, `0`)       | vraća prvi                    |
| `Single`           | `InvalidOperationException`   | `InvalidOperationException`   |

`Single` koristimo kada bi više od jednog pogotka bila **greška**, npr. traženje studenta po broju indeksa.

### 2.4 Materijalizacija

`ToList`, `ToArray` i `ToDictionary` izvrše upit odmah i rezultat spreme u kolekciju:

```csharp
var rang = studenti.OrderByDescending(s => s.Bodovi).Select(s => s.Ime).ToList();
Console.WriteLine($"Top 3: {string.Join(", ", rang.Take(3))}; ostali: {string.Join(", ", rang.Skip(3))}");

Dictionary<string, int> bodoviPoImenu = studenti.ToDictionary(s => s.Ime, s => s.Bodovi);
Console.WriteLine($"Lejla ima {bodoviPoImenu["Lejla"]} bodova");
```
```
Top 3: Lejla, Emina, Ajna; ostali: Emir, Amar, Hana, Tarik
Lejla ima 96 bodova
```

`rang` koristimo dva puta, pa smo ga materijalizovali: bez `ToList()` bi se sortiranje izvršilo dva puta.

| Odloženo (vraća sekvencu) | Odmah (vraća vrijednost ili kolekciju) |
| ------------------------- | -------------------------------------- |
| `Where`, `Select`, `OrderBy`, `GroupBy`, `Take`, `Skip`, `Distinct` | `Count`, `Sum`, `Average`, `Max`, `First`, `Any`, `ToList`, `ToDictionary` |

<details>
<summary>Za one koji žele više: ostali operatori (SelectMany, Distinct, Except, ToLookup, CountBy, Join, let)</summary>

Svi primjeri su u [Linq/Program.cs](Linq/Program.cs).
```csharp
// SelectMany: niz nizova -> jedna sekvenca
string[] recenice = ["LINQ je super", "async je isto super"];
recenice.SelectMany(r => r.Split(' '));                  // LINQ | je | super | async | je | isto | super

// Skupovne operacije: kao HashSet<T>, ali vraćaju novu sekvencu
studenti.Select(s => s.Grad).Distinct();                 // Zenica, Kakanj, Travnik
studenti.Select(s => s.Ime).Except(["Ajna", "Tarik", "Lejla"]);

// Chunk: blokovi fiksne veličine
rang.Chunk(2);                                           // [Lejla, Emina], [Ajna, Emir], ...

// ToLookup: "rječnik lista", za nepostojeći ključ vraća praznu sekvencu
var poGradu = studenti.ToLookup(s => s.Grad);
poGradu["Kakanj"];                                       // Tarik, Emir

// CountBy (.NET 9): brojanje po ključu bez GroupBy
foreach (var (grad, broj) in studenti.CountBy(s => s.Grad)) { ... }

// Join: kao INNER JOIN u SQL-u; LeftJoin (.NET 10) zadržava i elemente bez para
studenti.Join(gradovi, s => s.Grad, g => g.Naziv, (s, g) => $"{s.Ime} ({g.PostanskiBroj})");

// let: pomoćna varijabla u query sintaksi
from s in studenti
let razlika = s.Bodovi - prosjek
where razlika > 0
select $"{s.Ime} (+{razlika:F1})";
```
Knjiga u tabeli 12.1 uz neke operatore piše "C# 10+" ili "C# 14+". To su verzije **.NET-a**, a ne jezika: `Chunk`, `MinBy`, `MaxBy` i `DistinctBy` su iz .NET 6, `Index` i `CountBy` iz .NET 9, a `LeftJoin` iz .NET 10.

</details>

### Isprobajmo zajedno

> [!TIP]
> **Isprobajmo zajedno:** ispišite imena studenata iz Zenice, sortirana abecedno. Napišite upit u **obje** sintakse.

<details>
<summary>Odgovor</summary>

```csharp
var q = from s in studenti where s.Grad == "Zenica" orderby s.Ime select s.Ime;
var m = studenti.Where(s => s.Grad == "Zenica").OrderBy(s => s.Ime).Select(s => s.Ime);
Console.WriteLine(string.Join(", ", m));   // Ajna, Amar, Emina
```

</details>

> [!TIP]
> **Isprobajmo zajedno:** za svaki grad ispišite studenta sa najviše bodova, npr. `Zenica: Emina (92)`.

<details>
<summary>Odgovor</summary>

```csharp
foreach (var g in studenti.GroupBy(s => s.Grad))
{
    var naj = g.MaxBy(s => s.Bodovi)!;
    Console.WriteLine($"{g.Key}: {naj.Ime} ({naj.Bodovi})");
}
```
```
Zenica: Emina (92)
Kakanj: Emir (71)
Travnik: Lejla (96)
```
`MaxBy` vraća `Student?` (za praznu sekvencu `null`). Grupa nikad nije prazna, pa `!` kaže kompajleru da `null` ne dolazi.

</details>

> [!NOTE]
> **Najava za EF Core** (knjiga 12.7). Sve dosad je bio LINQ nad podacima u memoriji (`IEnumerable<T>`), gdje se lambda izvršava za svaki element. Kod baze izvor je `IQueryable<T>`, a EF Core istu lambdu prevede u SQL. Pišemo iste `Where` i `OrderBy`, samo što ih izvršava baza.

---

## 3. Zadatak: narudžbe u prodavnici

Dat je zapis narudžbe i spisak narudžbi:

```csharp
record Narudzba(string Kupac, string Proizvod, string Kategorija, int Kolicina, decimal Cijena)
{
    public decimal Iznos => Kolicina * Cijena;
}

Narudzba[] narudzbe =
[
    new("Ajna", "Laptop", "Računari", 1, 1450.00m),
    new("Tarik", "Miš", "Oprema", 2, 25.50m),
    new("Ajna", "Monitor", "Računari", 2, 320.00m),
    new("Lejla", "Tastatura", "Oprema", 1, 60.00m),
    new("Emir", "Miš", "Oprema", 1, 25.50m),
    new("Tarik", "Laptop", "Računari", 1, 1450.00m),
    new("Lejla", "Slušalice", "Audio", 3, 80.00m),
    new("Emir", "Zvučnik", "Audio", 1, 150.00m),
    new("Ajna", "Miš", "Oprema", 1, 25.50m),
];
```

LINQ-om, bez ručnih petlji za obradu:

1. Ispišite ukupan prihod po kategoriji, od najveće kategorije prema najmanjoj.
2. Pronađite kupca koji je ukupno najviše potrošio.
3. Ispišite abecedno proizvode koje je naručilo više od jednog kupca.
4. Ispišite prosječan iznos narudžbe, da li postoji narudžba iznad 1000 KM i koji je proizvod prvi naručen iz kategorije `Audio`.

<details>
<summary>Rješenje</summary>

Vidi [Prodavnica/Program.cs](Prodavnica/Program.cs).
```csharp
var poKategoriji = narudzbe
    .GroupBy(n => n.Kategorija)
    .Select(g => (Kategorija: g.Key, Prihod: g.Sum(n => n.Iznos)))
    .OrderByDescending(k => k.Prihod);

var najboljiKupac = narudzbe
    .GroupBy(n => n.Kupac)
    .Select(g => (Kupac: g.Key, Ukupno: g.Sum(n => n.Iznos)))
    .MaxBy(k => k.Ukupno);

var popularni = narudzbe
    .GroupBy(n => n.Proizvod)
    .Where(g => g.Select(n => n.Kupac).Distinct().Count() > 1)
    .Select(g => g.Key)
    .Order();

Console.WriteLine($"Prosječan iznos narudžbe: {narudzbe.Average(n => n.Iznos):F2} KM");
Console.WriteLine($"Ima li narudžbi iznad 1000 KM: {narudzbe.Any(n => n.Iznos > 1000)}");
Console.WriteLine($"Prva narudžba iz kategorije Audio: {narudzbe.First(n => n.Kategorija == "Audio").Proizvod}");
```
Ispis:
```
Prihod po kategoriji:
  Računari    3540.00 KM
  Audio        390.00 KM
  Oprema       162.00 KM

Najbolji kupac: Ajna (2115.50 KM)
Naručilo više kupaca: Laptop, Miš
Prosječan iznos narudžbe: 454.67 KM
Ima li narudžbi iznad 1000 KM: True
Prva narudžba iz kategorije Audio: Slušalice
```
- `Iznos` je izračunato svojstvo zapisa, pa ga koristimo u `Sum`, `Average` i `Any` kao obično svojstvo.
- `GroupBy` i `Select` u n-torku daju "tabelu" kategorija i prihoda, a `MaxBy` nad njom vraća cijeli red (kupca i iznos), a ne samo broj.
- "Više od jednog kupca" nije isto što i "više od jedne narudžbe". Zato brojimo `Distinct` kupce u grupi, a ne `g.Count()`: da je Ajna dvaput naručila isti proizvod, `g.Count()` bi bio 2.
- Novac je `decimal`, a ne `double`, jer `double` ne može tačno zapisati iznose poput 0.10.

</details>

---

## 4. Asinhrono programiranje

_Knjiga: odjeljci 11.1-11.4, str. 479-491. Kod: [Asinhrono](Asinhrono/Program.cs)._

### 4.1 Zašto

Program često **čeka**: na disk, mrežu, bazu. Ako čekanje blokira nit, aplikacija sa prozorom se "zamrzne", a server troši jednu nit po zahtjevu koji samo čeka.

Uporedimo tri zahtjeva po 300 ms (`Thread.Sleep` i `Task.Delay` simuliraju čekanje na disk ili mrežu):

```csharp
// Sinhrono: Thread.Sleep blokira nit
Dohvati("Ocjene", 300);
Dohvati("Predmeti", 300);
Dohvati("Studenti", 300);

// Asinhrono, ali jedan za drugim
await DohvatiAsync("Ocjene", 300);
await DohvatiAsync("Predmeti", 300);
await DohvatiAsync("Studenti", 300);

// Pokreni sva tri, pa čekaj sva tri
Task<string> t1 = DohvatiAsync("Ocjene", 300);
Task<string> t2 = DohvatiAsync("Predmeti", 300);
Task<string> t3 = DohvatiAsync("Studenti", 300);
string[] rezultati = await Task.WhenAll(t1, t2, t3);

static string Dohvati(string naziv, int ms)
{
    Thread.Sleep(ms);       // blokira nit
    return $"{naziv} OK";
}

static async Task<string> DohvatiAsync(string naziv, int ms)
{
    await Task.Delay(ms);   // čeka bez blokiranja niti
    return $"{naziv} OK";
}
```
```
Sinhrono (Thread.Sleep):      ~900 ms
await jedan za drugim:        ~900 ms
Pokreni sve, pa Task.WhenAll: ~300 ms
Ocjene OK | Predmeti OK | Studenti OK
```

> [!warning]
> **Sama riječ `await` ne ubrzava ništa.** Drugi način je i dalje 900 ms, jer na svaki zahtjev čekamo prije nego pokrenemo sljedeći. Poziv `DohvatiAsync(...)` pokrene posao odmah i vrati `Task`, a `await` samo kaže "ovdje mi treba rezultat". Zato prvo pokrenemo sve, pa onda čekamo.

- **Sinhrono**: jedan posao za drugim, ukupno vrijeme je zbir.
- **Asinhrono**: dok jedan posao čeka, nit radi nešto drugo. Ukupno vrijeme je približno najduži posao.
- **Paralelno**: više poslova se fizički izvršava istovremeno, na više jezgri. Korisno za računanje.

### 4.2 `Task`, `async` i `await`

`Task` predstavlja operaciju koja će se završiti u budućnosti, a `Task<T>` operaciju koja će tada dati vrijednost tipa `T`. Metoda sa modifikatorom `async` smije koristiti `await`, i tada:
- ako zadatak **nije** gotov, metoda se "pauzira" i **vraća kontrolu pozivaocu**, a nit je slobodna;
- kad zadatak završi, metoda **nastavlja** od tog mjesta, sa svim lokalnim varijablama.

```csharp
Console.WriteLine("A: prije poziva");
Task posao = PrikaziRedoslijed();
Console.WriteLine("C: poziv se vratio, a metoda još čeka");
await posao;
Console.WriteLine("E: posao završen");

static async Task PrikaziRedoslijed()
{
    Console.WriteLine("B: u metodi, prije await");
    await Task.Delay(100);
    Console.WriteLine("D: nastavak poslije await");
}
```
```
A: prije poziva
B: u metodi, prije await
C: poziv se vratio, a metoda još čeka
D: nastavak poslije await
E: posao završen
```

`B` se ispisuje odmah: `async` metoda radi **sinhrono do prvog `await`** koji mora čekati, a tek tada se vraća pozivaocu. Kompajler to postiže tako što metodu pretvori u **mašinu stanja** (knjiga, slika 11.2), slično kao kod `yield return`.

Pravila koja trebate znati:
- Povratni tip je `Task` (bez vrijednosti) ili `Task<T>` (u tijelu pišemo `return t;`). Ime metode završava sa `Async`.
- **I/O-bound** posao (fajl, mreža, baza): `await` na gotovoj `...Async` metodi (`File.ReadAllTextAsync`). **CPU-bound** posao (računanje): `await Task.Run(() => ...)`, da ne blokira pozivajuću nit.
- U top-level kodu `await` pišemo direktno. U klasičnom projektu: `static async Task Main(string[] args)`.

> [!warning]
> **`async void` izbjegavajte.** Pozivalac ne dobija `Task`, pa ne može čekati kraj metode niti uhvatiti njen izuzetak, koji obično sruši program (knjiga, Kod 11.11). Jedini izuzetak je rukovalac događajem (vježba 9), jer potpis traži `void`.

---

## 5. Kompozicija, otkazivanje i izuzeci

_Knjiga: odjeljci 11.5-11.7, str. 491-502. Kod: [Asinhrono](Asinhrono/Program.cs)._

### 5.1 `WhenAll` i `WhenAny`

- `Task.WhenAll(zadaci)` završava kada **svi** zadaci završe i vraća `T[]` istim redoslijedom kao ulazni zadaci.
- `Task.WhenAny(zadaci)` završava kada **prvi** zadatak završi i vraća taj zadatak.

```csharp
Task<string>[] serveri =
[
    DohvatiAsync("Server A", 300),
    DohvatiAsync("Server B", 100),
    DohvatiAsync("Server C", 500),
];
Task<string> prvi = await Task.WhenAny(serveri);
Console.WriteLine($"Najbrži: {await prvi}; završenih: {serveri.Count(s => s.IsCompleted)} od {serveri.Length}");
await Task.WhenAll(serveri);   // ne ostavljamo zadatke "bez nadzora"
```
```
Najbrži: Server B OK; završenih: 1 od 3
```

`await Task.WhenAny(...)` vraća **zadatak**, pa treba još `await prvi` da dobijemo string (zadatak je već gotov, pa taj `await` ne čeka).

### 5.2 Otkazivanje

Otkazivanje je **kooperativno**: niko ne "ubija" zadatak spolja. Pozivalac pošalje signal, a metoda ga sama provjerava.
- `CancellationTokenSource` šalje signal: `Cancel()` odmah ili `CancelAfter(vrijeme)`.
- `CancellationToken` (`cts.Token`) prosljeđujemo metodi kao zadnji parametar.
- Metoda provjerava token (`token.ThrowIfCancellationRequested()`) i prosljeđuje ga dalje (`Task.Delay(ms, token)`).
- Otkazivanje se javlja izuzetkom `OperationCanceledException`.

```csharp
using (var cts = new CancellationTokenSource())
{
    cts.CancelAfter(TimeSpan.FromMilliseconds(350));
    try
    {
        await DugaObrada(cts.Token);
        Console.WriteLine("Obrada završena");
    }
    catch (OperationCanceledException)
    {
        Console.WriteLine("Obrada otkazana");
    }
}

static async Task DugaObrada(CancellationToken token)
{
    for (int korak = 1; korak <= 10; korak++)
    {
        token.ThrowIfCancellationRequested();
        Console.WriteLine($"  korak {korak}/10");
        await Task.Delay(100, token);
    }
}
```
```
  korak 1/10
  korak 2/10
  korak 3/10
  korak 4/10
Obrada otkazana
```

Koraci počinju u 0, 100, 200 i 300 ms. U 350 ms signal stiže dok traje četvrti `Task.Delay`, koji tada baca `TaskCanceledException` (izvedena iz `OperationCanceledException`).

### 5.3 Izuzeci

Kada `async` metoda baci izuzetak, on se **sačuva u zadatku** (`Status = Faulted`) i baca se tek na `await`. Zato ga hvatamo običnim `try`/`catch` oko `await`:

```csharp
Task losZadatak = BaciNakon("Baza nije dostupna", 50);
Console.WriteLine($"Zadatak kreiran, izuzetak još nije bačen (Status = {losZadatak.Status})");
try
{
    await losZadatak;
}
catch (InvalidOperationException ex)
{
    Console.WriteLine($"Uhvaćen na await: {ex.Message} (Status = {losZadatak.Status})");
}
```
```
Zadatak kreiran, izuzetak još nije bačen (Status = WaitingForActivation)
Uhvaćen na await: Baza nije dostupna (Status = Faulted)
```

> [!warning]
> **Ne blokirajte na asinhronom kodu.** `zadatak.Result` i `zadatak.Wait()` blokiraju nit dok zadatak ne završi, a u aplikaciji sa korisničkim interfejsom mogu izazvati i zastoj (deadlock, knjiga 11.13.1). Pravilo je "async sve do vrha": ko poziva `async` metodu, i sam je `async` i koristi `await`.

### Isprobajmo zajedno

> [!TIP]
> **Isprobajmo zajedno:** koliko traje ovaj kod, otprilike 300, 500 ili 800 ms? Pogodite, pa izmjerite sa `Stopwatch`.
> ```csharp
> Task a = Task.Delay(500);
> Task b = Task.Delay(300);
> await a;
> await b;
> ```

<details>
<summary>Odgovor</summary>

Oko **500 ms**. Oba odbrojavanja počinju pri pozivu `Task.Delay`. Dok čekamo `a`, `b` se već završi, pa `await b` ne čeka ništa. Sa `await Task.Delay(500); await Task.Delay(300);` bilo bi 800 ms.

</details>

> [!TIP]
> **Isprobajmo zajedno:** "baza" ocjena je rječnik, a dohvat jedne ocjene traje 300 ms:
> ```csharp
> Dictionary<string, int> baza = new() { ["Ajna"] = 9, ["Tarik"] = 6, ["Emina"] = 10, ["Lejla"] = 8, ["Emir"] = 7 };
>
> async Task<int> DohvatiOcjenuAsync(string student)
> {
>     await Task.Delay(300);
>     return baza[student];
> }
> ```
> Dohvatite ocjene svih pet studenata **uporedo** (oko 300 ms, a ne 1500 ms) i ispišite prosjek. Probajte u jednom redu, sa `Select` i `Task.WhenAll`.

<details>
<summary>Odgovor</summary>

```csharp
int[] ocjene = await Task.WhenAll(baza.Keys.Select(DohvatiOcjenuAsync));
Console.WriteLine($"Prosjek: {ocjene.Average():F2}");   // Prosjek: 8.00
```
`Select` za svakog studenta pozove `DohvatiOcjenuAsync` i pokrene pet zadataka, a `WhenAll` ih sačeka i vrati `int[]`. Ovo je najčešći obrazac u kojem se LINQ i `async` sreću.

</details>

<details>
<summary>Za one koji žele više: WaitAsync, više izuzetaka, asinhrone sekvence, paralelizam</summary>

- **`WaitAsync`** (11.5.4): `await zadatak.WaitAsync(TimeSpan.FromMilliseconds(200))` baca `TimeoutException` ako zadatak ne završi na vrijeme. Pazite: prestane **čekati**, ali posao i dalje radi u pozadini. Za stvarni prekid treba otkazivanje.
- **Više izuzetaka kod `WhenAll`** (11.7.1): `await` baca samo prvi izuzetak. Svi su u `zadatak.Exception.InnerExceptions`, gdje je `zadatak` vrijednost koju je vratio `Task.WhenAll` (zato je spremamo u varijablu). Primjer je u [Asinhrono/Program.cs](Asinhrono/Program.cs).
- **Asinhrona sekvenca** (11.9): `async IAsyncEnumerable<T>` sa `yield return`, čitanje sa `await foreach`. Knjiga piše "C# 12+", a postoji od **C# 8**.
- **Paralelizam i dijeljeno stanje** (11.11-11.12): `Parallel.ForEach`, PLINQ (`AsParallel()`), `lock`, `Interlocked.Increment`, `ConcurrentDictionary`, `Channel<T>`. Knjiga, zadaci 11.5 i 11.6.

</details>

---

## 6. Zadatak: preuzimanja sa rokom

Spojite obje teme. (Knjiga, zadatak 11.2, prošireno.)

1. Napišite `async Task<int> PreuzmiAsync(string naziv, int ms, CancellationToken token)` koja simulira preuzimanje fajla (`Task.Delay`), na kraju ispiše `Preuzeto: naziv` i vrati veličinu u KB (`ms * 12`).
2. Za trajanja `[100, 200, 300, 400, 500]` LINQ-om pokrenite pet preuzimanja uporedo, sa jednim tokenom koji se otkazuje nakon 250 ms.
3. Sačekajte sva preuzimanja i uhvatite `OperationCanceledException`.
4. LINQ-om nad zadacima ispišite koja su preuzimanja uspjela (`IsCompletedSuccessfully`), koja su otkazana (`IsCanceled`) i ukupno preuzetih KB.

<details>
<summary>Rješenje</summary>

Vidi [Preuzimanja/Program.cs](Preuzimanja/Program.cs).
```csharp
using var cts = new CancellationTokenSource();
cts.CancelAfter(TimeSpan.FromMilliseconds(250));

int[] trajanja = [100, 200, 300, 400, 500];

var preuzimanja = trajanja
    .Select(ms =>
    {
        string naziv = $"fajl-{ms}.zip";
        return (Naziv: naziv, Zadatak: PreuzmiAsync(naziv, ms, cts.Token));
    })
    .ToList();   // bez ToList bi svaki obilazak upita ponovo pokrenuo preuzimanja

try
{
    await Task.WhenAll(preuzimanja.Select(p => p.Zadatak));
    Console.WriteLine("Sva preuzimanja su završena.");
}
catch (OperationCanceledException)
{
    Console.WriteLine("Rok od 250 ms je istekao, preostala preuzimanja su otkazana.");
}

// Svi zadaci su sada završeni (uspješno ili otkazano), pa Result ne blokira
var uspjesna = preuzimanja
    .Where(p => p.Zadatak.IsCompletedSuccessfully)
    .Select(p => (p.Naziv, Kb: p.Zadatak.Result))
    .ToList();

var otkazana = preuzimanja
    .Where(p => p.Zadatak.IsCanceled)
    .Select(p => p.Naziv);

static async Task<int> PreuzmiAsync(string naziv, int ms, CancellationToken token)
{
    await Task.Delay(ms, token);
    Console.WriteLine($"Preuzeto: {naziv}");
    return ms * 12;
}
```
Ispis:
```
Preuzeto: fajl-100.zip
Preuzeto: fajl-200.zip
Rok od 250 ms je istekao, preostala preuzimanja su otkazana.

Uspješno (2): fajl-100.zip 1200 KB, fajl-200.zip 2400 KB
Otkazano: fajl-300.zip, fajl-400.zip, fajl-500.zip
Ukupno preuzeto: 3600 KB
Pokrenuto preuzimanja: 5
```

</details>

<details>
<summary>Pitanje</summary>

Šta bi se desilo da obrišemo `.ToList()` nakon `Select`? Program se i dalje kompajlira.

</details>

<details>
<summary>Odgovor</summary>

`preuzimanja` bi bio upit, pa bi se `PreuzmiAsync` pozvao pri **svakom** obilasku: u `WhenAll`, za `uspjesna` i za `otkazana`. Brojač `pokrenuto` u programu to pokazuje:
```
Uspješno (0):
Otkazano: fajl-100.zip, fajl-200.zip, fajl-300.zip, fajl-400.zip, fajl-500.zip
Ukupno preuzeto: 0 KB
Pokrenuto preuzimanja: 15
```
`uspjesna` i `otkazana` gledaju **nova** preuzimanja, pokrenuta sa već otkazanim tokenom, pa su sva odmah otkazana. Kada `Select` pokreće zadatke, rezultat odmah materijalizujte.

</details>

---

## Zadatak za samostalni rad: obrada fajlova

(Knjiga, zadatak 11.7, prošireno.) Napišite program koji:
1. u privremenom folderu (`Path.GetTempPath()`) napravi tri tekstualna fajla, upisujući ih uporedo sa `File.WriteAllTextAsync` i `Task.WhenAll`,
2. pročita sva tri uporedo sa `File.ReadAllTextAsync`,
3. LINQ-om ispiše broj riječi u svakom fajlu i riječi koje se ponavljaju u svim fajlovima zajedno, sortirane po broju pojavljivanja,
4. na kraju obriše folder, i kada obrada baci izuzetak.

<details>
<summary>Rješenje</summary>

Vidi [Fajlovi/Program.cs](Fajlovi/Program.cs).
```csharp
await Task.WhenAll(sadrzaji.Select(s => File.WriteAllTextAsync(Path.Combine(folder, s.Key), s.Value)));

try
{
    string[] putanje = [.. sadrzaji.Keys.Select(ime => Path.Combine(folder, ime))];
    string[] tekstovi = await Task.WhenAll(putanje.Select(p => File.ReadAllTextAsync(p)));

    var fajlovi = putanje.Zip(tekstovi, (putanja, tekst) => (Ime: Path.GetFileName(putanja), Rijeci: Rijeci(tekst)))
        .ToList();

    var najcesce = fajlovi
        .SelectMany(f => f.Rijeci)
        .CountBy(r => r)
        .Where(p => p.Value > 1)
        .OrderByDescending(p => p.Value)
        .ThenBy(p => p.Key);
}
finally
{
    Directory.Delete(folder, recursive: true);
}
```
```
oop.txt    11 riječi
linq.txt   16 riječi
async.txt  10 riječi

Riječi koje se ponavljaju: je (4), a (2), ga (2), kad (2), klasa (2), ne (2), nit (2), objekat (2), upit (2)

Obrisan folder oopj-vjezba-12
```
`WhenAll` vraća tekstove istim redoslijedom kao putanje, pa ih `Zip` spaja u parove. `finally` (vježba 10) briše folder i kad nešto pukne.

</details>

<details>
<summary>Dodatak 1: FizzBuzz u jednom izrazu</summary>

Za brojeve od 1 do 15 ispišite `Fizz` (djeljiv sa 3), `Buzz` (sa 5), `FizzBuzz` (sa oba) ili sam broj. Bez petlje: `Enumerable.Range`, `Select` i izraz `switch` sa pozicijskim obrascem nad n-torkom (vježba 11).

</details>

<details>
<summary>Rješenje</summary>

```csharp
var fb = Enumerable.Range(1, 15).Select(n => (n % 3, n % 5) switch
{
    (0, 0) => "FizzBuzz",
    (0, _) => "Fizz",
    (_, 0) => "Buzz",
    _ => n.ToString(),
});
Console.WriteLine(string.Join(" ", fb));   // 1 2 Fizz 4 Buzz Fizz 7 8 Fizz Buzz 11 Fizz 13 14 FizzBuzz
```
Grana `(0, 0)` mora biti prva, inače bi `(0, _)` uhvatila i 15.

</details>

<details>
<summary>Dodatak 2: vlastiti LINQ operator</summary>

(Knjiga, zadatak 12.6.) Napišite metodu proširenja `Medijana()` nad `IEnumerable<double>`: sortirajte elemente i vratite srednji, a za paran broj elemenata prosjek dva srednja. Za praznu sekvencu bacite `InvalidOperationException`.

</details>

<details>
<summary>Rješenje</summary>

```csharp
static class Prosirenja
{
    /// <exception cref="InvalidOperationException">Sekvenca je prazna.</exception>
    public static double Medijana(this IEnumerable<double> izvor)
    {
        double[] s = [.. izvor.Order()];
        if (s.Length == 0)
            throw new InvalidOperationException("Sekvenca je prazna.");

        int sredina = s.Length / 2;
        return s.Length % 2 == 1 ? s[sredina] : (s[sredina - 1] + s[sredina]) / 2;
    }
}

Console.WriteLine(new double[] { 7, 1, 5, 3 }.Medijana());                                   // 4
Console.WriteLine(studenti.Where(s => s.Grad != "Kakanj").Select(s => (double)s.Bodovi).Medijana());   // 87
```
Ovako su napisani i pravi LINQ operatori: statička metoda sa `this IEnumerable<T>`.

</details>

---

## Pitanja za provjeru

1. Šta je LINQ operator, gledano kao C# metoda?
2. Šta znači da LINQ upit ima odloženo izvršavanje? Navedite dva operatora koja izvršavaju upit odmah.
3. Koja je razlika između `Max` i `MaxBy`? Između `First` i `Single`?
4. Zašto `await DohvatiAsync(a); await DohvatiAsync(b);` nije brže od sinhronog koda? Kako ga ubrzati?
5. Šta se dešava kada izvršavanje `async` metode dođe do `await` nad nedovršenim zadatkom?
6. Zašto je `async void` opasan i gdje je ipak dozvoljen?
7. Šta znači da je otkazivanje kooperativno? Koji izuzetak signalizira otkazivanje?

<details>
<summary>Odgovori</summary>

1. Metoda proširenja nad `IEnumerable<T>` (klasa `Enumerable`) koja prima delegat, najčešće lambdu.
2. Upit se pri definisanju ne izvršava, nego tek pri obilasku, i to iznova pri svakom obilasku. Odmah se izvršavaju npr. `ToList`, `Count`, `First`, `Any`.
3. `Max` vraća najveću vrijednost, a `MaxBy` element sa najvećom vrijednošću. `First` vraća prvi pogodak i ne smeta mu ako ih ima više, a `Single` tada baca `InvalidOperationException`.
4. Drugi zahtjev se pokreće tek kad prvi završi, pa je ukupno vrijeme zbir. Treba prvo pokrenuti oba, pa čekati oba: `await Task.WhenAll(DohvatiAsync(a), DohvatiAsync(b))`.
5. Metoda vraća nedovršen `Task` pozivaocu i oslobađa nit. Kad zadatak završi, nastavlja od tog `await` sa sačuvanim lokalnim varijablama.
6. Pozivalac ne dobija `Task`, pa ne može čekati kraj metode niti uhvatiti izuzetak, koji obično sruši program. Dozvoljen je samo za rukovaoce događajima.
7. Pozivalac preko `CancellationTokenSource` postavi signal, a metoda sama provjerava token i prekine se. Signal je `OperationCanceledException` (ili izvedena `TaskCanceledException`).

</details>

## Izvori

- Dželihodžić, Hadžajlić, Tabak - _Objektno-orijentisano programiranje u C#_, poglavlja 11 i 12 (2. izdanje)
- Language Integrated Query (LINQ): https://learn.microsoft.com/en-us/dotnet/csharp/linq/
- Standard query operators: https://learn.microsoft.com/en-us/dotnet/csharp/linq/standard-query-operators/
- Asynchronous programming with async and await: https://learn.microsoft.com/en-us/dotnet/csharp/asynchronous-programming/
- Cancellation in managed threads: https://learn.microsoft.com/en-us/dotnet/standard/threading/cancellation-in-managed-threads

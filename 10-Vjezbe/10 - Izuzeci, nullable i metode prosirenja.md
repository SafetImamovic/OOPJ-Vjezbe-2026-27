# 10 - Izuzeci, nullable tipovi i metode proširenja

> Knjiga (2. izdanje): poglavlje 7, odjeljak 7.7 Izuzeci (str. 281-304); poglavlje 8, odjeljci 8.2-8.3 Nullable tipovi (str. 321-331) i 8.4 Metode proširenja (str. 332-337). Odjeljci 7.5 i 7.6 samo ukratko (dio 7). Prethodno: [09 - Događaji i lambda izrazi](../09-Vjezbe/09%20-%20Dogadjaji%20i%20lambda%20izrazi.md).

> [!NOTE]
> **Cilj ove vježbe**
> Nakon ove vježbe trebali biste:
> 1. pisati `try`, `catch` i `finally` i objasniti redoslijed izvršavanja,
> 2. napisati vlastitu klasu izuzetka i proslijediti uzrok kroz `InnerException`,
> 3. objasniti razliku između `throw;` i `throw ex;`, te kada koristiti `TryParse` umjesto izuzetka,
> 4. koristiti `int?`, `HasValue`, `Value`, `??`, `??=` i `?.`,
> 5. napisati metodu proširenja i objasniti kako je kompajler razrješava.

> [!TIP]
> **Plan časa (2 sata):** kviz (~15 min) → 1. izuzeci (~35 min) → 2. zadatak (~15 min) → 3. nullable (~20 min) → 4. metode proširenja (~20 min) → 5. zadatak (~10 min).
> Blokovi "Za one koji žele više", zadatak Knjiga i Knjizara i dio o stablima izraza i anonimnim tipovima su za samostalni rad.

Kod uz ovu vježbu: [Izuzeci](Izuzeci/Program.cs), [Ocjene](Ocjene/Program.cs) (rješenje zadatka 2), [Prosirenja](Prosirenja/Program.cs) (rješenje zadatka 5), [NullableDemo](NullableDemo/Program.cs) (zadatak za samostalni rad), [StablaIAnonimniTipovi](StablaIAnonimniTipovi/Program.cs). Pokrenite sa `dotnet run` iz foldera projekta.

> [!TIP]
> Anonimne metode (`delegate (int a, int b) { return a + b; }`, odjeljak 7.4) ste vidjeli na sedmici 8. U novom kodu ih zamjenjuju lambde, pa ih ovdje preskačemo.

---

## 1. Izuzeci

Neke greške se dese tek **pri izvršavanju**: korisnik unese tekst umjesto broja, datoteka ne postoji, dijelimo nulom. Metoda tada ne može obaviti posao i mora to javiti pozivaocu. U C# se to radi **izuzetkom**: objektom klase izvedene iz `System.Exception`.

Metoda koja otkrije problem **baca** (`throw`) izuzetak. Izvršavanje se prekida, a CLR traži najbliži blok koji ga **hvata** (`catch`).

> [!TIP]
> **Isprobajmo zajedno:** otkucajte `int broj = int.Parse("abc");` **bez** `try` i pokrenite. Šta piše u poruci i na kojoj liniji je greška? Zatim kod omotajte u `try`/`catch (FormatException)` sa `finally` i probajte i ulaze `"42"` i `"99999999999"`. Šta se desi sa zadnjim?

### 1.1 `try`, `catch` i `finally`

```csharp
try
{
    int broj = int.Parse(ulaz);
    Console.WriteLine($"Broj: {broj}");
}
catch (FormatException)
{
    Console.WriteLine("Nije cijeli broj.");
}
catch (OverflowException)
{
    Console.WriteLine("Izvan opsega tipa int.");
}
catch (Exception ex)
{
    Console.WriteLine($"Nepredviđeno: {ex.GetType().Name}");
}
finally
{
    Console.WriteLine("Izvršava se uvijek.");
}
```

| Ulaz            | Šta baca `int.Parse`   | Koji `catch`          |
| --------------- | ---------------------- | --------------------- |
| `"42"`          | ništa                  | nijedan               |
| `"četrdeset"`   | `FormatException`      | prvi                  |
| `"99999999999"` | `OverflowException`    | drugi                 |
| `null`          | `ArgumentNullException`| `catch (Exception ex)`|

- Izvrši se **najviše jedan** `catch`: prvi čiji tip odgovara (ili je bazni tip izuzetka).
- `finally` se izvrši **uvijek**: i nakon uspjeha, i nakon uhvaćenog izuzetka, i pri `return` ili `break` iz `try`. Služi za čišćenje.
- Ako objekat izuzetka ne trebamo, ime izostavljamo: `catch (FormatException)`.

> [!warning]
> Blokovi `catch` idu **od specifičnih ka opštim**. Ako `catch (Exception)` stoji prvi, hvata sve, a ostali blokovi su nedostižni. Kompajler to odbija greškom CS0160.

> [!TIP]
> **Isprobajmo zajedno:** premjestite `catch (Exception)` na prvo mjesto i pokrenite `dotnet build`. Koju grešku javlja kompajler?

### 1.2 Hijerarhija i svojstva izuzetaka

`catch` hvata navedeni tip **i sve izvedene**. Zato `catch (ArgumentException)` hvata i `ArgumentNullException` i `ArgumentOutOfRangeException`.

| Tip                           | Kada nastaje                                        |
| ----------------------------- | --------------------------------------------------- |
| `ArgumentException`           | argument metode nije ispravan                       |
| `ArgumentNullException`       | argument je `null`, a ne smije biti                 |
| `ArgumentOutOfRangeException` | argument je izvan dozvoljenog opsega                |
| `InvalidOperationException`   | operacija nije dozvoljena u trenutnom stanju objekta|
| `FormatException`             | tekst nije u očekivanom formatu (`Parse`)           |
| `DivideByZeroException`       | cjelobrojno dijeljenje nulom                        |
| `KeyNotFoundException`        | ključ ne postoji u rječniku                         |
| `NullReferenceException`      | pristup preko `null` (greška u kodu)                |
| `IndexOutOfRangeException`    | indeks izvan granica niza (greška u kodu)           |

Najvažnija svojstva: `Message` (opis), `InnerException` (izuzetak koji je uzrokovao ovaj), `StackTrace` (put poziva). `ex.ToString()` daje sve odjednom, što je najbolje za dnevnik (log).

<details>
<summary>Pitanje 1</summary>

Šta ispisuje `10 / nula` za `int nula = 0`, a šta `10.0 / nula`?

</details>

<details>
<summary>Odgovor</summary>

Cjelobrojno dijeljenje baca `DivideByZeroException`. Dijeljenje u `double` ne baca izuzetak, nego daje beskonačnost (`double.PositiveInfinity`), po standardu IEEE 754.

</details>

<details>
<summary>Za one koji žele više: kako CLR obrađuje izuzetak</summary>

CLR radi u **dva prolaza** kroz stek poziva:

1. **Traženje:** ide naviše od mjesta izuzetka i traži `catch` čiji tip odgovara (i čiji filter `when` vraća `true`). Ništa se još ne izvršava.
2. **Odmotavanje:** vraća se do pronađenog `catch` i usput izvršava sve `finally` blokove. Na kraju izvrši `catch`.

Ako nijedan `catch` ne odgovara, izuzetak je **neobrađen** i program se ruši sa porukom `Unhandled exception`.

```csharp
try { Nivo1(); }
catch (Exception ex) when (Zabiljezi(ex)) { Console.WriteLine("4. catch"); }

static void Nivo1() { try { Nivo2(); } finally { Console.WriteLine("3. finally u Nivo1"); } }
static void Nivo2() { Console.WriteLine("1. baca"); throw new InvalidOperationException(); }
// Zabiljezi ispisuje "2. filter" i vraća true
```

Ispis je `1, 2, 3, 4`: filter se izvrši **prije** unutrašnjeg `finally`, iako je `finally` bliže mjestu greške.

</details>

<details>
<summary>Za one koji žele više: filteri `when`</summary>

Blok hvata izuzetak samo ako tip odgovara **i** uslov je tačan:

```csharp
catch (ServisException ex) when (ex.Kod == 404)
{
    Console.WriteLine("resurs ne postoji");
}
catch (ServisException ex) when (ex.Kod >= 500)
{
    Console.WriteLine("greška servera, pokušaj ponovo");
}
```

Ako filter vrati `false`, izuzetak nije ni uhvaćen, pa stek ostaje netaknut za dijagnostiku.

</details>

### 1.3 Bacanje izuzetaka i provjera argumenata

Bacamo **najspecifičniji** odgovarajući tip, sa porukom u punoj rečenici. `throw` može stajati i kao izraz (C# 7):

```csharp
public string Ime { get; } = ime ?? throw new ArgumentNullException(nameof(ime));
```

Za provjeru argumenata na početku metode .NET ima gotove metode:

```csharp
public void Isplati(decimal iznos)
{
    ArgumentOutOfRangeException.ThrowIfNegativeOrZero(iznos);
    // ...
}
```

Postoje i `ArgumentNullException.ThrowIfNull(x)`, `ArgumentException.ThrowIfNullOrWhiteSpace(s)`, `ArgumentOutOfRangeException.ThrowIfGreaterThan(n, max)` i slične. Izuzetak sam zna ime parametra (`ex.ParamName`).

### 1.4 Vlastite klase izuzetaka

Kada domen ima svoje greške (nedovoljno sredstava, termin je zauzet), pravimo vlastitu klasu:

- izvodi se iz `Exception`,
- ime se završava na `Exception` (konvencija .NET-a, pa i uz bosanski naziv),
- ima tri standardna konstruktora (bez parametara, sa porukom, sa porukom i unutrašnjim izuzetkom),
- dodatni podaci su svojstva samo za čitanje.

```csharp
class NedovoljnoSredstavaException : Exception
{
    public NedovoljnoSredstavaException() { }
    public NedovoljnoSredstavaException(string poruka) : base(poruka) { }
    public NedovoljnoSredstavaException(string poruka, Exception unutrasnji)
        : base(poruka, unutrasnji) { }

    public NedovoljnoSredstavaException(decimal trazeno, decimal stanje)
        : base($"Traženo {trazeno:N2} KM, a stanje je {stanje:N2}.")
    {
        Trazeno = trazeno;
        Raspolozivo = stanje;
    }

    public decimal Trazeno { get; }
    public decimal Raspolozivo { get; }
    public decimal Nedostaje => Trazeno - Raspolozivo;
}
```

```csharp
public void Isplati(decimal iznos)
{
    ArgumentOutOfRangeException.ThrowIfNegativeOrZero(iznos);   // greška pozivaoca
    if (iznos > Stanje)
        throw new NedovoljnoSredstavaException(iznos, Stanje);  // greška domena
    Stanje -= iznos;
}
```

<details>
<summary>Pitanje 2</summary>

Na vježbi 09 smo nedovoljno sredstava javljali **događajem**, a ovdje **izuzetkom**. Kada je koji pristup bolji?

</details>

<details>
<summary>Odgovor</summary>

Izuzetak koristimo kada metoda **ne može obaviti posao** i pozivalac mora reagovati: isplata se nije desila, a ignorisanje bi bila greška. Događaj koristimo kada se nešto desilo, a **drugi objekti mogu, ali ne moraju** reagovati (SMS, dnevnik). Izdavač ne zna i ne treba znati ko sluša.

</details>

**Omotavanje.** Kad uhvatimo izuzetak niskog nivoa i bacamo novi, višeg nivoa, original prosljeđujemo kao `InnerException`, da se uzrok ne izgubi:

```csharp
catch (FormatException fe)
{
    throw new InvalidOperationException("Iznos se ne može učitati.", fe);
}
```

### 1.5 `throw;` naspram `throw ex;`

> [!TIP]
> **Isprobajmo zajedno:** napišite metodu `Obrada()` koja zove `Nivo2()`, a `Nivo2()` baca `InvalidOperationException`. U `Obrada()` izuzetak uhvatite, ispišite "zabilježeno" i uradite `throw;`. U glavnom programu ispišite `ex.StackTrace`. Pokrenite, pa `throw;` zamijenite sa `throw ex;` i pokrenite ponovo. Šta je nestalo iz traga?
>
> Imena oblika `g__Nivo2|0_1` su normalna: uz top-level naredbe kompajler metode pretvara u lokalne funkcije generisanog `Main`.

Kad izuzetak u `catch` samo zabilježimo i šaljemo dalje:

```csharp
catch (InvalidOperationException ex)
{
    Zabiljezi(ex);
    throw;        // ispravno: isti izuzetak, originalni StackTrace
    // throw ex;  // pogrešno: StackTrace počinje ovdje, mjesto greške se gubi
}
```

```
throw;    Obrada.Nivo3 <- Obrada.Nivo2 <- Obrada.Pokreni <- Main
throw ex; Obrada.Pokreni <- Main
```

<details>
<summary>Za one koji žele više: `using` i `Dispose`</summary>

Najčešća upotreba `finally` je oslobađanje resursa (datoteke, konekcije). Naredba `using` je skraćenica za `try`/`finally` sa pozivom `Dispose()`:

```csharp
using var dnevnik = new Resurs("dnevnik");
using var datoteka = new Resurs("datoteka");
throw new InvalidOperationException("prekid");
// Dispose: prvo datoteka, pa dnevnik (obrnut redoslijed), i to prije catch-a
```

</details>

### 1.6 `TryParse`: kada izuzetak nije potreban

Izuzeci su za **izuzetne** situacije i skupi su. Kada je neuspjeh očekivan (korisnički unos), koristimo obrazac `Try...`:

```csharp
if (int.TryParse(unos, out int broj))
    Console.WriteLine(broj);
else
    Console.WriteLine("Nije broj.");
```

> [!warning]
> **Šta ne raditi:**
> - prazan `catch { }` koji "proguta" grešku, pa program nastavi u neispravnom stanju,
> - `catch (Exception)` svuda, umjesto samo na najvišem nivou aplikacije,
> - izuzeci za kontrolu toka (umjesto `if`),
> - `throw ex;`,
> - bacanje `Exception`, `NullReferenceException` ili `IndexOutOfRangeException` iz vlastitog koda.

---

## 2. Zadatak: učitavanje ocjena

(Knjiga, zadatak 7.5.) Napišite klasu `NevazecaOcjenaException` sa standardnim konstruktorima i svojstvima `Linija` i `Tekst`. Metoda `UcitajOcjene(string[] linije)` prima linije oblika `"Ajna;9"` i vraća listu parova `(Ime, Ocjena)`.

- Ako ocjena nije broj, uhvatite `FormatException` i bacite `NevazecaOcjenaException` sa originalom kao `InnerException`.
- Ako ocjena nije između 5 i 10, bacite `NevazecaOcjenaException` bez unutrašnjeg izuzetka.
- Glavni program neka za nekoliko nizova linija ispiše rezultat, ili poruku, broj linije i tip unutrašnjeg izuzetka (ako postoji).

<details>
<summary>Rješenje</summary>

Vidi [Ocjene/Program.cs](Ocjene/Program.cs). Ključni dio:
```csharp
int ocjena;
try
{
    ocjena = int.Parse(dijelovi[1]);
}
catch (FormatException fe)
{
    throw new NevazecaOcjenaException("Ocjena nije broj.", brojLinije, linije[i], fe);
}

if (ocjena is < 5 or > 10)
    throw new NevazecaOcjenaException("Ocjena mora biti između 5 i 10.", brojLinije, linije[i]);
```
Ispis:
```
OK: Ajna 9, Haris 7, Emina 10
Greška u liniji 2 ('Haris;sedam'): Ocjena nije broj.
  uzrok: FormatException
Greška u liniji 3 ('Emina;11'): Ocjena mora biti između 5 i 10.
```

</details>

---

## 3. Nullable tipovi

_Knjiga: odjeljci 8.2-8.3, str. 321-331._

Referentni tipovi (`string`, klase) mogu biti `null`. Vrijednosni tipovi (`int`, `double`, `DateTime`, `bool`) ne mogu:

```csharp
string ime = null;     // dozvoljeno (uz upozorenje, vidi 3.3)
int kolicina = null;   // greška: int ne može biti null
```

Šta kad je količina stvarno nepoznata? `0` je lažan podatak (znači "nema ih"), `-1` je "magična vrijednost" koju svi moraju znati. Rješenje je dodati `?` iza tipa:

```csharp
int? kolicina = null;     // može biti broj ili null
DateTime? datum = null;
```

`int?` je skraćeni zapis za strukturu `Nullable<int>` (tj. `Nullable<Int32>`). To je i dalje vrijednosni tip, ali pamti još jedno polje: da li vrijednost postoji.

### 3.1 `HasValue` i `Value`

```csharp
int? kolicina = 42;

if (kolicina.HasValue)
{
    int stvarna = kolicina.Value;
    Console.WriteLine(stvarna);
}
```

Ako je `kolicina == null`, `kolicina.Value` baca `InvalidOperationException`. Zato se `Value` čita tek nakon provjere.

<details>
<summary>Pitanje 3</summary>

Šta ispiše `int? a = null; Console.WriteLine(a.HasValue);`, a šta `Console.WriteLine(a);`?

</details>

<details>
<summary>Odgovor</summary>

Prvo ispiše `False`. Drugo ispiše **praznu liniju**: `null` se pretvori u prazan string, bez izuzetka.

</details>

### 3.2 Operatori `??`, `??=` i `?.`

| Operator | Engleski naziv                      | Značenje                                       | Primjer                    |
| -------- | ----------------------------------- | ---------------------------------------------- | -------------------------- |
| `??`     | null-coalescing operator            | vrijednost lijevo, a ako je `null`, onda desno | `int k = kolicina ?? 0;`   |
| `??=`    | null-coalescing assignment operator | dodijeli desno samo ako je lijevo `null`       | `kolicina ??= 10;`         |
| `?.`     | null-conditional operator           | pozovi član samo ako objekat nije `null`       | `k.BrojKopija?.ToString()` |

Najčešća kombinacija (iz zadatka ispod): `k.BrojKopija?.ToString() ?? "N/A"`. Ako nema vrijednosti, `?.` vrati `null`, a `??` ga zamijeni tekstom.

Lanac `??` vraća prvu vrijednost koja nije `null`: `a ?? b ?? c`.

<details>
<summary>Za one koji žele više: podignuti operatori (lifted operators)</summary>

**Problem.** Operatori `+`, `<` itd. postoje za `int`, ali struktura `Nullable<int>` ih sama ne definiše. Ipak, ovo radi:

```csharp
int? x = 5;
Console.WriteLine(x + 1);    // 6
Console.WriteLine(x < 10);   // True
```

**Zašto radi.** Kompajler za svaki operator tipa `int` automatski napravi i verziju za `int?`. Kaže se da je operator **podignut** (lifted) sa `int` na `int?`. Ako nijedan operand nije `null`, podignuti operator radi isto kao obični. Kad je neki operand `null`, rezultat zavisi od vrste operatora (knjiga, odjeljak 8.2.2, str. 323). Primjeri, uz `int? x = 5;` i `int? y = null;`:

| Izraz       | Rezultat | Zašto                                      |
| ----------- | -------- | ------------------------------------------ |
| `x + y`     | `null`   | aritmetika sa `null` daje `null`           |
| `y < 6`     | `false`  | relacijski operator sa `null` daje `false` |
| `y > 6`     | `false`  | isto, iako je ovo "suprotno" od `y < 6`    |
| `y == null` | `true`   | oba su `null`, dakle jednaki               |
| `y == 5`    | `false`  | samo jedan je `null`, dakle nisu jednaki   |
| `y != 5`    | `true`   | suprotno od `y == 5`                       |

> [!warning]
> `y < 6` i `y >= 6` su **oba** `false` kad je `y == null`. Zato `!(y < 6)` nije isto što i `y >= 6`. Ovo je izvor tihih grešaka u filtrima (`Where(k => k.BrojKopija < 5)` ne vraća knjige bez podataka).

</details>

<details>
<summary>Za one koji žele više: nullable i LINQ</summary>

Ovo se pojavljuje na ispitima (`int? GodineIskustva`), pa se vraćamo na to uz LINQ na sljedećoj vježbi:

```csharp
var najvise = knjige.MaxBy(k => k.BrojKopija);   // null se tretira kao "najmanje"
double? prosjek = knjige.Average(k => k.BrojKopija);   // preskače null
```

- `Average` i `Sum` nad `int?` **preskaču** `null`; ako su svi `null`, `Average` vraća `null`, a `Sum` vraća `0`.
- Kad ništa nije pronađeno, rezultat je `null`: uvijek `najvise?.Naziv`, nikad `najvise.Naziv`.
- Za sortiranje po `int?` `null` ide **na početak** pri rastućem (`OrderBy`), a **na kraj** pri opadajućem (`OrderByDescending`).

</details>

### 3.3 Nullable reference types (`string?`)

_Knjiga: odjeljak 8.3, str. 326-331 (upozorenja kompajlera, operator `!`, atributi za analizu)._

Ne brkati sa `int?`. Uz `<Nullable>enable</Nullable>` u `.csproj`, kompajler upozorava (CS8600 i slična) kad `null` može završiti u `string`, a `string?` označava da je `null` dozvoljen. Tip u memoriji se ne mijenja.

| Zapis     | Vrijedi za         | Šta je                          |
| --------- | ------------------ | ------------------------------- |
| `int?`    | vrijednosne tipove | stvarni tip `Nullable<int>`     |
| `string?` | referentne tipove  | oznaka za kompajler, upozorenja |

---

## 4. Metode proširenja

> [!TIP]
> **Isprobajmo zajedno:** otkucajte `"Zenica".PocinjeVelikimSlovom()` i pokrenite `dotnet build`. Zašto ne radi? Dodajte klasu `StringProsirenja` iz primjera ispod pa pokrenite ponovo. Na kraju iz metode obrišite `this`: šta prestaje raditi, a šta i dalje radi?

_Knjiga: odjeljak 8.4, str. 332-337._

Metoda proširenja (extension method) dodaje metodu **postojećem** tipu, bez mijenjanja tog tipa, bez nasljeđivanja i bez njegovog izvornog koda. Tako su napravljeni svi LINQ operatori: `Where` i `Select` nisu dio `IEnumerable<T>`, nego su proširenja nad njim.

Pravila:

1. metoda je `static` i nalazi se u `static` klasi (koja nije generička ni ugniježđena),
2. prvi parametar ima modifikator `this` i određuje tip koji se proširuje,
3. metoda je vidljiva tek kad je njen imenski prostor uvezen sa `using`.

```csharp
static class StringProsirenja
{
    public static bool PocinjeVelikimSlovom(this string s) =>
        !string.IsNullOrEmpty(s) && char.IsUpper(s[0]);
}

Console.WriteLine("Zenica".PocinjeVelikimSlovom());                 // True
Console.WriteLine(StringProsirenja.PocinjeVelikimSlovom("Zenica"));  // isto, nakon prevođenja
```

Poziv `"Zenica".PocinjeVelikimSlovom()` je samo lakši zapis. Kompajler ga prevodi u običan poziv statičke metode.

**Najveća korist je nad interfejsom.** Jedna metoda nad `IEnumerable<T>` odmah radi za nizove, liste i sve druge kolekcije:

```csharp
static class IspitProsirenja
{
    public static double Prosjek(this IEnumerable<Ispit> ispiti) =>
        ispiti.Average(i => i.Ocjena);

    public static void Ispisi<T>(this IEnumerable<T> izvor, string naslov)
    {
        Console.WriteLine($"{naslov}:");
        foreach (T x in izvor)
            Console.WriteLine($"  - {x}");
    }
}

ispiti.Ispisi("Položeni ispiti");
new[] { "Zenica", "Tuzla" }.Ispisi("Gradovi");
```

> [!warning]
> **Ograničenja**
> - Proširenje **ne vidi privatne** članove tipa (greška CS0122). Radi samo sa javnim API-jem.
> - **Instancna metoda ima prednost.** Ako tip dobije metodu istog potpisa, proširenje se prestaje pozivati, i to bez upozorenja.
> - Razrješava se **statički**, prema tipu varijable, a ne prema stvarnom tipu objekta. Nema polimorfizma.
> - Može se pozvati nad `null`, jer se poziva statička metoda sa argumentom `null`.

<details>
<summary>Pitanje 4</summary>

Šta ispisuju posljednja dva reda?
```csharp
Ispit ispit = new("Fizika", 7);
object o = ispit;
Console.WriteLine(ispit.Oznaka());
Console.WriteLine(o.Oznaka());

static class P
{
    public static string Oznaka(this Ispit i) => "ispit";
    public static string Oznaka(this object o) => "neki objekat";
}
```

</details>

<details>
<summary>Odgovor</summary>

`ispit`, pa `neki objekat`. Objekat je isti, ali kompajler bira proširenje prema tipu **varijable** (`Ispit`, odnosno `object`), jer je to obična statička metoda, a ne virtuelna.

</details>

<details>
<summary>Za one koji žele više: blok `extension` (C# 14)</summary>

Od C# 14 (.NET 10) proširenja se mogu pisati u bloku `extension(Tip ime)`. Pored metoda, tako se mogu dodati i **svojstva**, statički članovi i operatori (knjiga, odjeljak 8.4.1):
```csharp
static class Prosirenja
{
    extension(string s)
    {
        public bool PocinjeVelikim => s.Length > 0 && char.IsUpper(s[0]);   // svojstvo
    }

    extension<T>(IEnumerable<T> izvor)
    {
        public bool JePrazna => !izvor.Any();
    }
}

Console.WriteLine("Zenica".PocinjeVelikim);   // bez zagrada
```
Stari zapis sa `this` je i dalje potpuno ispravan i daje isti prevedeni kod.

</details>

---

## 5. Zadatak: unos broja bez izuzetaka

Spojite sve tri teme današnje vježbe. Napišite dvije metode proširenja:

- `int? KaoBroj(this string? tekst)`: vraća broj ako je tekst cijeli broj (uz zanemarene razmake na krajevima), a inače `null`. **Nikada** ne baca izuzetak.
- `string IliNA(this int? broj)`: vraća broj kao tekst ili `"N/A"`.

Za unose `"42"`, `"  7 "`, `"sedam"`, `""` i `null` ispišite `'unos' -> rezultat`.

<details>
<summary>Rješenje</summary>

Vidi [Prosirenja/Program.cs](Prosirenja/Program.cs).
```csharp
public static int? KaoBroj(this string? tekst) =>
    int.TryParse(tekst?.Trim(), out int broj) ? broj : null;

public static string IliNA(this int? broj) => broj?.ToString() ?? "N/A";
```
```
'42' -> 42
'  7 ' -> 7
'sedam' -> N/A
'' -> N/A
'null' -> N/A
```
`tekst?.Trim()` vraća `null` za `null`, a `TryParse(null, ...)` samo vrati `false`. Zato metoda radi i bez `try`/`catch`.

</details>

---

## Zadatak za samostalni rad: Knjiga i Knjizara

Napravite klasu `Knjiga`: `Naziv`, `int? BrojKopija`, `DateTime? DatumPublikacije`. Napravite klasu `Knjizara` sa metodom `PrikaziInfoKnjige(Knjiga k)` koja ispisuje podatke, a za nepoznate vrijednosti piše `N/A` odnosno `Nema dostupnog datuma`. U `Main`-u napravite četiri knjige (sve podatke, samo kopije, samo naziv, bez ičega).

<details>
<summary>Rješenje</summary>

Vidi [Knjiga.cs](NullableDemo/Knjiga.cs) i [Knjizara.cs](NullableDemo/Knjizara.cs).
```csharp
public class Knjiga
{
    public required string Naziv { get; init; }
    public int? BrojKopija { get; init; }
    public DateTime? DatumPublikacije { get; init; }
}

public void PrikaziInfoKnjige(Knjiga k)
{
    string kopije = k.BrojKopija?.ToString() ?? "N/A";
    string datum = k.DatumPublikacije?.ToString("dd.MM.yyyy") ?? "Nema dostupnog datuma";
    Console.WriteLine($"Naslov: {k.Naziv}\nBroj kopija: {kopije}\nDatum: {datum}");
}
```
`required` i `init` su dodatak: naziv se mora zadati pri kreiranju, a poslije se ne mijenja.

</details>

<details>
<summary>Dodatak</summary>

Primijenite blok "Nullable i LINQ" na četiri knjige: ispišite knjigu sa najviše kopija, prosjek kopija i nazive knjiga bez podatka o kopijama.

</details>

<details>
<summary>Rješenje</summary>

```csharp
Console.WriteLine($"Najviše kopija: {knjige.MaxBy(k => k.BrojKopija)?.Naziv}");
Console.WriteLine($"Prosjek: {knjige.Average(k => k.BrojKopija)}");   // (10 + 4) / 2 = 7
var bezKopija = knjige.Where(k => !k.BrojKopija.HasValue).Select(k => k.Naziv);
```

</details>

---

## Za samostalno čitanje: stabla izraza i anonimni tipovi

_Knjiga: odjeljci 7.5 i 7.6, str. 275-281. Kod: [StablaIAnonimniTipovi](StablaIAnonimniTipovi/Program.cs)._

**Stablo izraza.** Ista lambda može postati delegat (izvršni kod) ili stablo izraza (podatak koji opisuje kod):

```csharp
Func<int, bool> kaoDelegat = x => x > 5 && x < 10;              // možemo je samo pozvati
Expression<Func<int, bool>> kaoStablo = x => x > 5 && x < 10;   // možemo je i pregledati
Console.WriteLine(kaoStablo);   // x => ((x > 5) AndAlso (x < 10))
```

Ovo koristi Entity Framework Core: od `Where(s => s.Prosjek >= 8.5)` dobija stablo i prevodi ga u SQL `WHERE Prosjek >= 8.5`. Vratićemo se na to uz EF Core.

**Anonimni tip** je klasa bez imena, sa svojstvima samo za čitanje:

```csharp
var osoba = new { Ime = "Mujo", Godine = 30 };
Console.WriteLine(osoba);   // { Ime = Mujo, Godine = 30 }
```

Glavna upotreba su projekcije u LINQ-u (`Select(s => new { s.Ime, s.Prosjek })`), pa ih detaljno radimo na sljedećoj vježbi.

---

## Pitanja za provjeru

1. Zašto `catch (Exception)` ne smije stajati ispred `catch (FormatException)`?
2. Šta vraća metoda ispod i zašto?
   ```csharp
   static int Vrati()
   {
       int x = 1;
       try { return x; }
       finally { x = 99; }
   }
   ```
3. Zašto `throw;` umjesto `throw ex;`?
4. Kada koristiti `int.TryParse` umjesto `int.Parse` u `try`/`catch`?
5. Koja je razlika između `a.Value` i `a ?? 0` kad je `a == null`?
6. Koja je razlika između `int?` i `string?`?
7. Zašto metoda proširenja ne može pročitati privatno polje tipa koji proširuje?

<details>
<summary>Odgovori</summary>

1. Izvršava se prvi `catch` čiji tip odgovara. `Exception` odgovara svemu, pa bi `FormatException` blok bio nedostižan (greška CS0160).
2. `1`: `return x;` izračuna vrijednost prije `finally`, pa izmjena `x` ne utiče na rezultat.
3. `throw;` čuva originalni `StackTrace`, pa se vidi gdje je greška nastala. `throw ex;` ga resetuje.
4. Kada je neispravan unos očekivan i čest (korisnički unos). Izuzeci su skupi i namijenjeni izuzetnim situacijama.
5. `a.Value` baca `InvalidOperationException`; `a ?? 0` vraća `0`.
6. `int?` je stvarni tip `Nullable<int>` (struktura sa `HasValue` i `Value`). `string?` je samo oznaka za kompajler, koji na osnovu nje daje upozorenja; tip u memoriji je i dalje `string`.
7. Metoda proširenja je obična statička metoda u drugoj klasi. Za kompajler je to vanjski kod, pa vidi samo javne članove.

</details>

## Izvori

- Dželihodžić, Hadžajlić, Tabak - _Objektno-orijentisano programiranje u C#_, poglavlja 7 i 8 (2. izdanje)
- Exceptions: https://learn.microsoft.com/en-us/dotnet/csharp/fundamentals/exceptions/
- Best practices for exceptions: https://learn.microsoft.com/en-us/dotnet/standard/exceptions/best-practices-for-exceptions
- Nullable value types: https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/builtin-types/nullable-value-types
- Extension methods: https://learn.microsoft.com/en-us/dotnet/csharp/programming-guide/classes-and-structs/extension-methods
- Expression trees: https://learn.microsoft.com/en-us/dotnet/csharp/advanced-topics/expression-trees/
- Anonymous types: https://learn.microsoft.com/en-us/dotnet/csharp/fundamentals/types/anonymous-types

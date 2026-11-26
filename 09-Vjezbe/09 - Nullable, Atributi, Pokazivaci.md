# 09 - Nullable tipovi, dekonstrukcija, atributi i pokazivači

> Knjiga (2. izdanje): poglavlje 8, odjeljci 8.2-8.3 Nullable (str. 321-331), 8.5.2 Dekonstrukcija (str. 340), 8.7.4 Pozicijski obrazac (str. 357), 8.8-8.9 Atributi i refleksija (str. 361-371), 8.10 Nesiguran kod i pokazivači (str. 371-376). Prethodno: n-torke, zapisi i prepoznavanje obrazaca (vježba 08).

> [!NOTE]
> **Cilj ove vježbe**
> Nakon ove vježbe trebali biste:
> 1. objasniti zašto `int` ne može biti `null` i kako `int?` to rješava,
> 2. koristiti `HasValue`, `Value`, `??`, `??=` i `?.`,
> 3. predvidjeti rezultat poređenja i aritmetike sa `null` (podignuti operatori),
> 4. napisati metodu `Deconstruct` i koristiti `var (a, b) = objekat;`,
> 5. napisati vlastiti atribut i pročitati ga refleksijom,
> 6. objasniti šta rade `unsafe`, `*`, `&` i `fixed` i zašto se rijetko koriste.

Kod uz ovu vježbu: [NullableDemo](NullableDemo/Program.cs), [Dekonstrukcija](Dekonstrukcija/Program.cs), [Atributi](Atributi/Program.cs), [Pokazivaci](Pokazivaci/Program.cs). Pokrenite sa `dotnet run` iz foldera projekta.

---

## 1. Nullable tipovi

Referentni tipovi (`string`, klase) mogu biti `null`. Vrijednosni tipovi (`int`, `double`, `DateTime`, `bool`) ne mogu:

```csharp
string ime = null;     // dozvoljeno (uz upozorenje, vidi 1.5)
int kolicina = null;   // greška: int ne može biti null
```

Šta kad je količina stvarno nepoznata? `0` je lažan podatak (znači "nema ih"), `-1` je "magična vrijednost" koju svi moraju znati. Rješenje je dodati `?` iza tipa:

```csharp
int? kolicina = null;     // može biti broj ili null
DateTime? datum = null;
```

`int?` je skraćeni zapis za strukturu `Nullable<int>` (tj. `Nullable<Int32>`). To je i dalje vrijednosni tip, ali pamti još jedno polje: da li vrijednost postoji.

### 1.1 `HasValue` i `Value`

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
<summary>Pitanje 1</summary>

Šta ispiše `int? a = null; Console.WriteLine(a.HasValue);`, a šta `Console.WriteLine(a);`?

</details>

<details>
<summary>Odgovor</summary>

Prvo ispiše `False`. Drugo ispiše **praznu liniju**: `null` se pretvori u prazan string, bez izuzetka.

</details>

### 1.2 Operatori `??`, `??=` i `?.`

| Operator | Engleski naziv                      | Značenje                                       | Primjer                    |
| -------- | ----------------------------------- | ---------------------------------------------- | -------------------------- |
| `??`     | null-coalescing operator            | vrijednost lijevo, a ako je `null`, onda desno | `int k = kolicina ?? 0;`   |
| `??=`    | null-coalescing assignment operator | dodijeli desno samo ako je lijevo `null`       | `kolicina ??= 10;`         |
| `?.`     | null-conditional operator           | pozovi član samo ako objekat nije `null`       | `k.BrojKopija?.ToString()` |

Najčešća kombinacija (iz zadatka ispod): `k.BrojKopija?.ToString() ?? "N/A"`. Ako nema vrijednosti, `?.` vrati `null`, a `??` ga zamijeni tekstom.

Lanac `??` vraća prvu vrijednost koja nije `null`: `a ?? b ?? c`.

### 1.3 Podignuti operatori (lifted operators)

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

### 1.4 Nullable i LINQ

Ovo je dio koji se pojavljuje na ispitima (`int? GodineIskustva`):

```csharp
var najvise = knjige.MaxBy(k => k.BrojKopija);   // null se tretira kao "najmanje"
double? prosjek = knjige.Average(k => k.BrojKopija);   // preskače null
```

- `Average` i `Sum` nad `int?` **preskaču** `null`; ako su svi `null`, `Average` vraća `null`, a `Sum` vraća `0`.
- Kad ništa nije pronađeno, rezultat je `null`: uvijek `najvise?.Naziv`, nikad `najvise.Naziv`.
- Za sortiranje po `int?` `null` ide **na početak** pri rastućem (`OrderBy`), a **na kraj** pri opadajućem (`OrderByDescending`).

### 1.5 Nullable reference types (`string?`)

_Knjiga: odjeljak 8.3, str. 326-331 (upozorenja kompajlera, operator `!`, atributi za analizu)._

Ne brkati sa `int?`. Uz `<Nullable>enable</Nullable>` u `.csproj`, kompajler upozorava (CS8600 i slična) kad `null` može završiti u `string`, a `string?` označava da je `null` dozvoljen. Tip u memoriji se ne mijenja.

| Zapis     | Vrijedi za         | Šta je                          |
| --------- | ------------------ | ------------------------------- |
| `int?`    | vrijednosne tipove | stvarni tip `Nullable<int>`     |
| `string?` | referentne tipove  | oznaka za kompajler, upozorenja |

---

## 2. Zadatak: Knjiga i Knjizara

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

Primijenite 1.4 na četiri knjige: ispišite knjigu sa najviše kopija, prosjek kopija i nazive knjiga bez podatka o kopijama.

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

## 3. Dekonstrukcija

Tuple se može razložiti na dijelove bez ikakve pripreme:

```csharp
var (ime, godine) = ("Ana", 20);
```

Isto želimo za vlastite klase. Dovoljno je dodati metodu `Deconstruct` sa `out` parametrima:

```csharp
class Tacka(int x, int y)
{
	    public int X { get; } = x;
	    public int Y { get; } = y;
	
	    public void Deconstruct(out int x, out int y) => (x, y) = (X, Y);
}

var (ox, oy) = new Tacka(5, 2);
var (_, samoY) = new Tacka(5, 2);   // _ je discard: tu vrijednost ne tražimo
```

Isti `Deconstruct` omogućava **pozicioni pattern** (vidi vježbu 08):

```csharp
if (t1 is (5, var y))
    Console.WriteLine($"X je 5, Y je {y}");

string opis = t1 switch
{
	    (0, 0)        => "ishodište",
	    (var x, 0)    => $"na X osi, x = {x}",
	    (0, var yy)   => $"na Y osi, y = {yy}",
	    _             => "negdje u ravni"
};
```

> [!NOTE]
> Knjiga: odjeljak 8.5.2 (str. 340) za tuple i odjeljak 8.7.4 (str. 357) za pozicijski obrazac. Kod u ovoj vježbi je naš primjer sa vlastitom klasom.

<details>
<summary>Zadatak</summary>

Klasi `Student` (`Ime`, `Prezime`, `Indeks`) dodajte `Deconstruct` i ispišite samo ime i prezime.

</details>

<details>
<summary>Rješenje</summary>

```csharp
public void Deconstruct(out string ime, out string prezime, out string indeks)
    => (ime, prezime, indeks) = (Ime, Prezime, Indeks);

var (i, p, _) = student;
```
Broj `out` parametara mora odgovarati broju varijabli sa lijeve strane (discard `_` zauzima mjesto). Može biti više preopterećenja `Deconstruct` sa različitim brojem parametara.

</details>

---

## 4. Atributi i refleksija

**Atribut** je metapodatak zakačen za dio koda: klasu, metodu ili svojstvo. Piše se u uglastim zagradama iznad deklaracije. Sam po sebi **ništa ne radi**; neko ga mora pročitati (kompajler, biblioteka ili naš kod).

Ugrađeni primjer koji čita kompajler:

```csharp
[Obsolete("Zastarjela metoda, koristiti Ispisi().")]
public void StaraMetoda() { }
```

Svaki poziv `StaraMetoda()` sada daje upozorenje CS0618 sa našom porukom.

### 4.1 Vlastiti atribut

Atribut je klasa koja nasljeđuje `Attribute`. Po konvenciji se zove `...Attribute`, a pri upotrebi se sufiks izostavlja:

```csharp
[AttributeUsage(AttributeTargets.Property)]
public class ObaveznoAttribute : Attribute { }

public class Korisnik
{
    [Obavezno] public string? Ime { get; set; }       // piše se [Obavezno], ne [ObaveznoAttribute]
    [Obavezno] public string? Prezime { get; set; }
    public string? Email { get; set; }
}
```

`AttributeUsage` ograničava gdje se atribut smije staviti (ovdje samo na svojstva).

### 4.2 Čitanje atributa: refleksija

_Knjiga: odjeljak 8.9.1 (str. 368) isti obrazac razvija do kraja: apstraktni `ValidacijaAttribute`, pravila `Obavezno` i `Raspon`, pa jedna opšta metoda koja ih čita._

**Refleksija** je sposobnost programa da u toku izvršavanja ispita vlastite tipove.

```csharp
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
```

Metoda radi za **bilo koju** klasu, jer ne zna unaprijed koja svojstva postoje. Atribut sa parametrom (npr. `[Opis("tekst")]`) čita se sa `GetCustomAttribute<OpisAttribute>()`.

<details>
<summary>Zadatak</summary>

Poznata slaba tačka: ako provjerimo samo `Ime == null`, korisnik sa `Ime = ""` prođe validaciju. Zašto? Kako popraviti?

</details>

<details>
<summary>Odgovor</summary>

Prazan string nije `null`. Provjera mora biti `string.IsNullOrWhiteSpace(vrijednost)`, koja hvata `null`, `""` i `"   "`. Ako svojstva nisu `string`, `as string` daje `null` pa bi ih validator pogrešno prijavio; za brojeve bi trebalo proširiti logiku.

</details>

> [!NOTE]
> Refleksija je spora i narušava čitljivost, pa se u običnom poslovnom kodu rijetko piše ručno. Koriste je biblioteke iza scene: EF Core čita svojstva modela, serijalizatori čitaju atribute. To ćemo vidjeti od vježbe 12.

---

## 5. Pokazivači i `unsafe`

C# je u pravilu **siguran jezik**: nema direktnog pristupa memoriji, a GC upravlja objektima. U `unsafe` kontekstu to se isključuje i dobijamo pokazivače kao u C-u:

| Sintaksa     | Značenje                                       |
| ------------ | ---------------------------------------------- |
| `int* p`     | pokazivač na `int`                             |
| `&broj`      | adresa varijable `broj`                        |
| `*p`         | vrijednost na koju `p` pokazuje (dereferenciranje) |

```csharp
unsafe
{
    int broj = 42;
    int* p = &broj;
    *p = 100;                  // broj je sada 100
}
```

Projekat se mora kompajlirati sa `<AllowUnsafeBlocks>true</AllowUnsafeBlocks>` u `.csproj`, inače kompajler javlja grešku.

### `fixed`

GC smije premjestiti objekte u memoriji. Adresa elementa niza bi tada postala nevažeća, pa blok `fixed` niz "prikuje" dok radimo sa pokazivačem:

```csharp
int[] brojevi = { 10, 20, 30, 40 };
fixed (int* a = &brojevi[0], b = &brojevi[1])
{
    Zamijeni(a, b);            // static unsafe void Zamijeni(int* a, int* b)
}
```

> [!NOTE]
> Pokazivači se u praksi koriste za rad sa native bibliotekama i u kodu kritičnom za performanse. Sigurna alternativa bez `unsafe` su `stackalloc` i `Span<T>` (knjiga 8.10.2, str. 374). Za ovaj predmet je dovoljno razumjeti koncept i objasniti čemu služi `fixed`.

<details>
<summary>Pitanje</summary>

Zašto ne možemo uzeti `&brojevi[0]` bez `fixed`?

</details>

<details>
<summary>Odgovor</summary>

Niz je upravljani objekat na heap-u koji GC može premjestiti. Pokazivač bi tada pokazivao na staru lokaciju. `fixed` zabranjuje premještanje dok je blok aktivan.

</details>

---

## Pitanja za provjeru

1. Koja je razlika između `a.Value` i `a ?? 0` kad je `a == null`?
2. Zašto `if (t is (5, var y))` radi samo ako klasa ima `Deconstruct`?
3. Čemu služi `[AttributeUsage]` i šta se desi ako atribut stavimo na pogrešno mjesto?
4. Zašto atribut bez refleksije (ili kompajlera) ne radi ništa?

<details>
<summary>Odgovori</summary>

1. `a.Value` baca `InvalidOperationException`; `a ?? 0` vraća `0`.
2. Pozicioni pattern kompajler pretvara u poziv `Deconstruct` da dobije dijelove za poređenje.
3. Ograničava gdje se atribut smije staviti; na pogrešnom mjestu je greška pri kompajliranju.
4. Atribut je samo podatak. Neko mora pozvati `GetCustomAttribute`/`IsDefined` ili ga kompajler mora poznavati (`Obsolete`).

</details>

## Izvori

- Dželihodžić, Hadžajlić, Tabak - _Objektno-orijentisano programiranje u C#_, poglavlje 8 (2. izdanje)
- Nullable value types: https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/builtin-types/nullable-value-types
- Nullable reference types: https://learn.microsoft.com/en-us/dotnet/csharp/nullable-references
- Deconstructing tuples and other types: https://learn.microsoft.com/en-us/dotnet/csharp/fundamentals/functional/deconstruct
- Atributi: https://learn.microsoft.com/en-us/dotnet/csharp/advanced-topics/reflection-and-attributes/
- Unsafe kod i pokazivači: https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/unsafe-code

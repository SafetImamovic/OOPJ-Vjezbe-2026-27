# 09 - Događaji i lambda izrazi

> Knjiga (2. izdanje): poglavlje 7, odjeljci 7.2 Događaji (str. 258-266) i 7.3 Lambda izrazi (str. 266-274). Prethodno: delegati (7.1), sedmice 7 i 8 kod asistenta Tabaka.

> [!NOTE]
> **Cilj ove vježbe**
> Nakon ove vježbe trebali biste:
> 1. objasniti zašto javno polje tipa delegata nije dovoljno i šta ključna riječ `event` zabranjuje,
> 2. napisati događaj po standardnom .NET obrascu (`EventHandler<T>`, `EventArgs`, `OnNaziv`),
> 3. pretplatiti se na događaj i odjaviti se sa njega,
> 4. objasniti kako kompajler određuje tip lambde (ciljno tipiziranje, prirodni tip),
> 5. objasniti closure i prepoznati zamku sa brojačem petlje `for`.

Kod uz ovu vježbu: [Dogadjaji](Dogadjaji/Program.cs), [Lambde](Lambde/Program.cs), [Narudzbe](Narudzbe/Program.cs) (rješenje zadatka). Pokrenite sa `dotnet run` iz foldera projekta.

---

## 0. Podsjetnik: sedmice 7 i 8

Na prošlim vježbama ste vidjeli:

- delegat kao tip koji predstavlja metodu, i delegat kao parametar metode,
- višestruki (multicast) delegat sa `+=` i `-=`,
- anonimne metode i osnovnu sintaksu lambda izraza: `(a, b) => a + b`,
- ugrađene delegate `Action`, `Func` i `Predicate` (npr. `studenti.FindAll(s => s.Bodovi >= 55)`),
- prvi događaj: `Senzor` sa `event TemperaturaHandler? PrevisokaTemperatura`.

Danas idemo dublje u obje teme: **zašto** `event` i kako se događaji pišu u stvarnim .NET bibliotekama, te šta se dešava "ispod haube" lambde (closure) i gdje to pravi greške.

<details>
<summary>Za početak: Zadatak 5 sa prošle sedmice</summary>

Ko je uradio Zadatak 5 (`BankovniRacun` sa događajem `NedovoljnoSredstava`)? Na kraju odjeljka 1.3 ćemo ga prepraviti na standardni .NET obrazac.

</details>

---

## 1. Događaji

Objekat koji javlja da se nešto desilo je **izdavač** (publisher). Objekti koji primaju obavijest su **pretplatnici** (subscribers). Izdavač ne zna ko su pretplatnici niti koliko ih ima. Ovo je obrazac **posmatrač** (observer).

### 1.1 Problem: javno polje tipa delegata

Višestruki delegat već radi skoro sve što treba. Zašto onda ne bismo napravili samo javno polje?

```csharp
class Racun
{
        public Action<decimal>? PromjenaStanja;   // javno polje!
        public decimal Stanje { get; private set; }

        public void Uplati(decimal iznos)
        {
                Stanje += iznos;
                PromjenaStanja?.Invoke(Stanje);
        }
}
```

Dok svi koriste `+=`, sve radi. Ali javno polje dozvoljava i dvije opasne stvari:

```csharp
racun.PromjenaStanja += s => Console.WriteLine($"SMS: {s} KM");
racun.PromjenaStanja += s => Console.WriteLine($"Dnevnik: {s} KM");

racun.PromjenaStanja = s => Console.WriteLine("Samo ja");   // 1. briše SMS i dnevnik
racun.PromjenaStanja(1_000_000m);                           // 2. "objavi" uplatu koje nije bilo
```

Samo izdavač zna kada se nešto desilo, pa samo on smije obavijestiti pretplatnike. Pretplatnici smiju samo da se prijave i odjave.

### 1.2 Ključna riječ `event`

Dovoljno je dodati `event` ispred tipa:

```csharp
public event Action<decimal>? PromjenaStanja;
```

Unutar klase događaj se koristi kao obično polje. Van klase su dozvoljeni **samo** `+=` i `-=`, a sve ostalo je greška CS0070:

| Operacija izvan klase                | Javno polje-delegat | `event` |
| ------------------------------------ | ------------------- | ------- |
| pretplata `X += m`                   | da                  | da      |
| odjava `X -= m`                      | da                  | da      |
| dodjela (briše ostale pretplatnike)  | da                  | CS0070  |
| poziv `X()` ili `X?.Invoke()`        | da                  | CS0070  |

> [!TIP]
> Događaj je prema delegatu ono što je svojstvo prema polju: **kontroliše pristup**. Kompajler generiše privatno polje i dva pristupnika, `add` i `remove`, koje pozivaju `+=` i `-=`.

### 1.3 Standardni .NET obrazac

Sve .NET biblioteke pišu događaje na isti način, pa ih svaki programer odmah prepoznaje:

1. Tip je `EventHandler` (bez podataka) ili `EventHandler<TEventArgs>`. Potpis obrađivača je uvijek `void (object? sender, TEventArgs e)`.
2. Podaci idu u klasu izvedenu iz `EventArgs`, čije se ime završava na `EventArgs`, sa svojstvima samo za čitanje.
3. Ime događaja je glagol ili glagolski pridjev: `NiskoStanje`, `StatusPromijenjen`, `Kliknuto`.
4. Događaj se okida iz `protected virtual void OnNaziv(...)`.
5. Poziv ide preko `?.Invoke(this, e)`, jer događaj bez pretplatnika ima vrijednost `null`.

```csharp
class NiskoStanjeEventArgs(decimal stanje) : EventArgs
{
        public decimal Stanje { get; } = stanje;
}

class BankovniRacun(string broj, decimal donjaGranica)
{
        public string Broj { get; } = broj;
        public decimal Stanje { get; private set; }

        public event EventHandler<NiskoStanjeEventArgs>? NiskoStanje;

        public void Isplati(decimal iznos)
        {
                Stanje -= iznos;
                if (Stanje < donjaGranica)
                        OnNiskoStanje(new NiskoStanjeEventArgs(Stanje));
        }

        protected virtual void OnNiskoStanje(NiskoStanjeEventArgs e) =>
                NiskoStanje?.Invoke(this, e);
}
```

Metoda `Isplati` ne zna ništa o SMS-u ni dnevniku. Ona samo provjeri uslov i javi. Pretplata:

```csharp
racun.NiskoStanje += PosaljiSms;                                        // imenovana metoda
racun.NiskoStanje += (_, e) => Console.WriteLine($"Dnevnik: {e.Stanje}"); // lambda (vidi 2.)

static void PosaljiSms(object? posiljalac, NiskoStanjeEventArgs e)
{
        var r = (BankovniRacun)posiljalac!;
        Console.WriteLine($"SMS za {r.Broj}: stanje {e.Stanje:N2} KM");
}
```

<details>
<summary>Pitanje 1</summary>

Zašto pišemo `NiskoStanje?.Invoke(this, e)`, a ne samo `NiskoStanje(this, e)`?

</details>

<details>
<summary>Odgovor</summary>

Ako se niko nije pretplatio, `NiskoStanje` je `null` i direktan poziv baca `NullReferenceException`. `?.` poziva samo ako postoji bar jedan pretplatnik. U višenitnom kodu je to i sigurnije od `if (NiskoStanje != null)`, jer se vrijednost čita samo jednom.

</details>

<details>
<summary>Zadatak: prepravite Zadatak 5 sa prošle sedmice</summary>

U Zadatku 5 događaj `NedovoljnoSredstava` vjerovatno koristi vlastiti delegat, npr. `delegate void NedovoljnoHandler(decimal iznos);`. Prepravite ga na standardni obrazac: `NedovoljnoSredstavaEventArgs` (traženi iznos i stanje), `EventHandler<...>` i `OnNedovoljnoSredstava`.

</details>

<details>
<summary>Rješenje</summary>

```csharp
class NedovoljnoSredstavaEventArgs(decimal trazeno, decimal stanje) : EventArgs
{
    public decimal Trazeno { get; } = trazeno;
    public decimal Stanje { get; } = stanje;
}

class BankovniRacun(string broj)
{
    public string Broj { get; } = broj;
    public decimal Stanje { get; private set; }

    public event EventHandler<NedovoljnoSredstavaEventArgs>? NedovoljnoSredstava;

    public void Isplati(decimal iznos)
    {
        if (iznos > Stanje)
        {
            OnNedovoljnoSredstava(new NedovoljnoSredstavaEventArgs(iznos, Stanje));
            return;
        }
        Stanje -= iznos;
    }

    protected virtual void OnNedovoljnoSredstava(NedovoljnoSredstavaEventArgs e) =>
        NedovoljnoSredstava?.Invoke(this, e);
}
```
Prednosti: pretplatnik dobija i račun (`sender`) i sve podatke (`e`), a novi podatak (npr. datum) dodajemo u `EventArgs` bez promjene potpisa svih pretplatnika. Na sljedećim vježbama ćemo vidjeti i drugi pristup ovom problemu: izuzetak `NedovoljnoSredstavaException`.

</details>

### 1.4 Odjava i curenje memorije

Odjavljuje se operatorom `-=` i **istim** delegatom. Svaka lambda pravi novi delegat, pa ovo ne radi:

```csharp
senzor.Mjerenje += (_, t) => Console.WriteLine($"A: {t}");
senzor.Mjerenje -= (_, t) => Console.WriteLine($"A: {t}");   // druga lambda, ništa se ne odjavi
```

Ako planiramo odjavu, lambdu sačuvamo u varijablu:

```csharp
EventHandler<int> b = (_, t) => Console.WriteLine($"B: {t}");
senzor.Mjerenje += b;
senzor.Mjerenje -= b;   // radi
```

> [!warning]
> Delegat drži referencu na pretplatnika. Ako izdavač živi dugo (glavni prozor, servis), a pretplatnik kratko (dijalog), GC ne može osloboditi pretplatnika dok se ne odjavi. Ovo je jedan od najčešćih uzroka **curenja memorije** u .NET aplikacijama. Za svaki `+=` planirajte i `-=` (knjiga, 7.2.5, str. 263).

---

## 2. Lambda izrazi

**Lambda izraz** je anonimna funkcija koju kompajler pretvara u delegat. Osnovnu sintaksu ste vidjeli na prošlim vježbama, pa samo kratak podsjetnik:

```csharp
Func<int, int> kvadrat = x => x * x;                 // jedan parametar: zagrade nisu obavezne
Func<int, int, bool> jednaki = (x, y) => x == y;     // više parametara: u zagradama
Action pozdravSvima = () => Console.WriteLine("Zdravo!");   // bez parametara
Action<string> pozdrav = ime => { Console.WriteLine($"Zdravo, {ime}!"); };   // blok naredbi
```

### 2.1 Tip lambde i odbacivanje parametara

Tipove parametara kompajler zaključuje iz delegata na lijevoj strani. To je **ciljno tipiziranje**: u `Func<int, int> kvadrat = x => x * x;` tip `x` dolazi iz `Func<int, int>`.

Od C# 10 lambda može stajati i uz `var`, ali samo ako tipovi parametara pišu u njoj samoj:

```csharp
var kraciOd = (int x, string s) => s.Length < x;   // Func<int, string, bool>
var kvadrat = x => x * x;                          // greška CS8917: odakle tip za x?
```

Parametre koje ne koristimo odbacujemo znakom `_`. Ovo je česta pojava kod događaja:

```csharp
dugme.Kliknuto += (_, _) => Console.WriteLine("Klik!");
```

<details>
<summary>Pitanje 2</summary>

Koje od ovih linija se kompajliraju i koji je tip varijable?
```csharp
var a = (string s) => s.Length;
var b = s => s.Length;
Func<string, int> c = s => s.Length;
```

</details>

<details>
<summary>Odgovor</summary>

`a` se kompajlira, tip je `Func<string, int>` (prirodni tip, jer je tip parametra naveden). `b` je greška CS8917: ni lambda ni lijeva strana ne kažu šta je `s`. `c` se kompajlira, jer tip dolazi s lijeve strane.

</details>

### 2.2 Hvatanje vanjskih varijabli (closure)

Lambda smije koristiti lokalne varijable iz okoline. Kažemo da ih je **uhvatila**, a lambda zajedno s njima je **zatvorenje** (closure).

```csharp
int faktor = 2;
Func<int, int> mnozilac = n => n * faktor;
Console.WriteLine(mnozilac(3));   // 6

faktor = 10;
Console.WriteLine(mnozilac(3));   // 30
```

Dvije ključne činjenice:

1. Lambda hvata **samu varijablu**, a ne njenu vrijednost. Vrijednost se čita pri pozivu, pa nakon promjene ispis je 30.
2. Uhvaćena varijabla **živi dok živi delegat**, čak i nakon povratka iz metode:

```csharp
static Func<int> NapraviBrojac()
{
    int stanje = 0;
    return () => ++stanje;
}

var a = NapraviBrojac();
Console.WriteLine($"{a()} {a()} {a()}");   // 1 2 3
```

Kompajler to radi tako što uhvaćenu varijablu premjesti u polje skrivene klase na heap-u. Zato hvatanje ima cijenu: alokaciju i duži životni vijek podataka.

### 2.3 Zamka: brojač petlje `for`

```csharp
var akcije = new List<Action>();
for (int i = 0; i < 3; i++)
{
    akcije.Add(() => Console.Write($"{i} "));
}
foreach (var a in akcije) a();   // 3 3 3
```

Varijabla `i` je **jedna** za cijelu petlju. Sve tri lambde hvataju istu varijablu i vide njenu posljednju vrijednost, 3.

<details>
<summary>Pitanje 3</summary>

Kako popraviti petlju da ispiše `0 1 2`?

</details>

<details>
<summary>Odgovor</summary>

Napraviti lokalnu kopiju u tijelu petlje. Tijelo je blok, pa nova varijabla nastaje u svakoj iteraciji:
```csharp
for (int i = 0; i < 3; i++)
{
    int kopija = i;
    akcije.Add(() => Console.Write($"{kopija} "));
}
```
`foreach` od C# 5 nema ovaj problem: iteraciona varijabla je nova u svakoj iteraciji.

</details>

### 2.4 Statička lambda

Lambda označena sa `static` ne smije hvatati lokalne varijable (greška CS8820). Konstante i statički članovi su dozvoljeni. Koristi se kad želimo biti sigurni da nema skrivene alokacije.

```csharp
const int Granica = 18;
Func<int, bool> punoljetan = static godine => godine >= Granica;   // OK
```

> [!NOTE]
> Za one koji žele više: lambde sa podrazumijevanim vrijednostima i `params` (C# 12), modifikatori `ref`/`out` bez tipova (C# 14) i asinhrone lambde opisani su u knjizi, odjeljci 7.3.4-7.3.10.

---

## 3. Zadatak: Narudžba sa događajem

Nastavak zadatka sa narudžbama i obavijestima iz sedmice 7. Umjesto da neko spolja poziva obavijesti, **narudžba sama javlja** kad joj se promijeni status.

1. Napravite `enum Status { Kreirana, Placena, Poslana, Isporucena }`.
2. Napravite `StatusEventArgs` sa svojstvima `Stari` i `Novi`, samo za čitanje.
3. Klasa `Narudzba` ima `Id`, `Kupac`, `Status` (privatni `set`) i događaj `StatusPromijenjen` po standardnom obrascu. Metoda `PromijeniStatus(Status novi)` okida događaj samo ako se status stvarno promijenio.
4. Pretplatnici: statičke metode `Email` i `Sms` u klasi `Obavijesti`, i lambda koja upisuje promjene u `List<string> dnevnik`.
5. U `Main`-u promijenite status nekoliko puta. Prije statusa `Poslana` odjavite SMS. Na kraju ispišite dnevnik.

<details>
<summary>Rješenje</summary>

Vidi [Narudzbe/Program.cs](Narudzbe/Program.cs). Ključni dio:
```csharp
class Narudzba(int id, string kupac)
{
    public int Id { get; } = id;
    public string Kupac { get; } = kupac;
    public Status Status { get; private set; } = Status.Kreirana;

    public event EventHandler<StatusEventArgs>? StatusPromijenjen;

    public void PromijeniStatus(Status novi)
    {
        if (novi == Status) return;
        var stari = Status;
        Status = novi;
        OnStatusPromijenjen(new StatusEventArgs(stari, novi));
    }

    protected virtual void OnStatusPromijenjen(StatusEventArgs e) =>
        StatusPromijenjen?.Invoke(this, e);
}

var dnevnik = new List<string>();
narudzba.StatusPromijenjen += Obavijesti.Email;
narudzba.StatusPromijenjen += Obavijesti.Sms;
narudzba.StatusPromijenjen += (_, e) => dnevnik.Add($"{e.Stari} -> {e.Novi}");
```
Lambda za dnevnik je closure: hvata lokalnu listu `dnevnik`. SMS se odjavljuje sa `narudzba.StatusPromijenjen -= Obavijesti.Sms;`, što radi jer je to imenovana metoda.

</details>

---

## Pitanja za provjeru

1. Koje dvije stvari javno polje tipa delegata dozvoljava, a `event` zabranjuje?
2. Šta su `sender` i `e` u potpisu obrađivača događaja?
3. Zašto `-=` sa lambdom napisanom direktno uz poziv ne odjavljuje pretplatnika?
4. Šta ispisuje kod ispod i zašto?
   ```csharp
   int x = 1;
   Func<int> f = () => x * 10;
   x = 5;
   Console.WriteLine(f());
   ```
5. Zašto `var f = x => x + 1;` ne kompajlira, a `Func<int, int> f = x => x + 1;` kompajlira?

<details>
<summary>Odgovori</summary>

1. Dodjelu (briše sve ostale pretplatnike) i poziv izvana ("lažna" obavijest).
2. `sender` je izdavač (objekat koji je okinuo događaj), a `e` nosi podatke o događaju.
3. Svaka lambda pravi novu instancu delegata, pa `-=` ne nađe ništa u listi. Lambdu treba sačuvati u varijablu.
4. `50`: lambda hvata varijablu `x`, a ne vrijednost, pa pri pozivu čita 5.
5. Bez tipa na lijevoj strani kompajler nema odakle zaključiti tip parametra `x` (CS8917).

</details>

## Izvori

- Dželihodžić, Hadžajlić, Tabak - _Objektno-orijentisano programiranje u C#_, poglavlje 7 (2. izdanje)
- Events: https://learn.microsoft.com/en-us/dotnet/csharp/programming-guide/events/
- Standard .NET event pattern: https://learn.microsoft.com/en-us/dotnet/csharp/event-pattern
- Lambda expressions: https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/operators/lambda-expressions

# 13 - EF Core, repozitorij i servis

> Knjiga (2. izdanje): 12.8-12.13 (str. 545-555); generički repozitorij u 6.6 (str. 224-225); ubacivanje zavisnosti u 5.10.2 (str. 191-192). Prethodno: [12 - LINQ i asinhrono programiranje](../12-Vjezbe/12%20-%20LINQ%20i%20asinhrono%20programiranje.md). Sljedeće: vježba 14, DI kontejner.

> [!NOTE]
> **Cilj ove vježbe:** napraviti konzolnu aplikaciju koja podatke čuva u bazi pomoću EF Core-a, sa kodom podijeljenim u slojeve. Radimo jedan projekat, `Biblioteka`, i kucamo ga zajedno od početka do kraja.

**Prije časa instalirajte** (treba internet):

| Alat                  | Instalacija                                          | Provjera              |
| --------------------- | ---------------------------------------------------- | --------------------- |
| **.NET SDK 10**       | [dotnet.microsoft.com](https://dotnet.microsoft.com/download/dotnet/10.0) | `dotnet --list-sdks` |
| **dotnet-ef**         | `dotnet tool install -g dotnet-ef --version "10.0.*"` | `dotnet ef --version` |
| **sqlite3** (Windows) | `winget install SQLite.SQLite`                       | `sqlite3 --version`   |
| **sqlite3** (Ubuntu)  | `sudo apt install sqlite3`                           | `sqlite3 --version`   |
| **sqlite3** (Fedora)  | `sudo dnf install sqlite`                            | `sqlite3 --version`   |
| **sqlite3** (macOS)   | već postoji                                          | `sqlite3 --version`   |
| **rg** (Windows)      | `winget install BurntSushi.ripgrep.MSVC`             | `rg --version`        |
| **git** (Windows)     | `winget install Git.Git`                             | `git --version`       |

Provjera za SDK mora ispisati red koji počinje sa `10.0`. Alat `dotnet-ef` služi za migracije, `sqlite3` za gledanje u bazu, a `rg` za traženje fajla baze. Na kraju u folderu `Biblioteka` iz repozitorija jednom pokrenite `dotnet build`, da se preuzmu paketi.

Ako `dotnet-ef` već imate u drugoj verziji, umjesto `install` napišite `update` i na kraj dodajte `--allow-downgrade`.

Ako terminal ne vidi novi alat, otvorite **novi** terminal. Verzija je svugdje `10.0.*` jer su projekti `net10.0`, a .NET 11 je već izašao: bez nje bi se preuzeo paket verzije 11, koji sa `net10.0` ne radi (greška `NU1202`).

---

## 1. Šta je šta

_Knjiga: odjeljci 12.8-12.9, str. 545-547._

- **ORM** (Object-Relational Mapping) prevodi između objekata i tabela. **EF Core** je ORM za .NET: mi pišemo C# i LINQ, a on SQL.
- **Entitet** je klasa čije objekte čuvamo u bazi. Klasa je tabela, svojstvo kolona, a objekat red.
- **`DbContext`** je sesija sa bazom. Svojstvo `DbSet<Knjiga> Knjige` u njemu predstavlja tabelu `Knjige`.
- **Migracija** je C# klasa koja opisuje jednu promjenu šeme baze. Baza pamti koje su migracije primijenjene.
- **SQLite** je baza u jednom fajlu, bez servera.

### Slojevi

Kod dijelimo po odgovornosti. Svaki sloj ima svoj folder i svoj namespace, npr. `Biblioteka.Models`. Novi fajl pravimo odmah u folderu sloja: `dotnet new class -n Knjiga -o Models`.

| Sloj           | Šta radi                                              | Šta ne smije                                  |
| -------------- | ----------------------------------------------------- | --------------------------------------------- |
| `Models`       | opisuje podatke: entiteti i delegat                    | znati za bazu, pravila ili konzolu            |
| `Data`         | povezuje modele sa bazom: kontekst i početni podaci   | sadržavati poslovna pravila                   |
| `Repositories` | čita i sprema podatke                                 | odlučivati šta je dozvoljeno                  |
| `Services`     | provjerava pravila i baca izuzetke                    | koristiti `DbContext` ili pisati na konzolu   |
| `Program.cs`   | pravi i spaja objekte, poziva servis, ispisuje        | sadržavati pravila ili upite                  |

![Dijagram slojeva: Program.cs poziva Services kroz IAppService, Services poziva Repositories kroz IRepository, Repositories poziva Data, a Data šalje SQL u SQLite bazu. Models koriste svi slojevi.](Images/slojevi.svg)

Pozivi idu samo **prema dolje**. Izuzetak je pokretanje: `Program.cs` napravi po jedan objekat iz svakog sloja i spoji ih, a zatim radi samo sa servisom.

Završeni projekat ([Biblioteka](Biblioteka/Program.cs)):

```
Biblioteka/
├── Models/
│   ├── Publikacija.cs
│   ├── Knjiga.cs
│   ├── Autor.cs
│   └── KnjigaFormatter.cs
├── Data/
│   ├── AppDbContext.cs
│   └── PocetniPodaci.cs
├── Repositories/
│   ├── IRepository.cs
│   ├── Repository.cs
│   └── KnjigaRepository.cs
├── Services/
│   ├── IAppService.cs
│   └── AppService.cs
├── Migrations/            (pravi ga dotnet ef)
├── Program.cs
└── Biblioteka.csproj
```

---

## 2. Zadatak

**Opis.** Napravite konzolnu aplikaciju `Biblioteka` koja u SQLite bazi čuva autore i njihove knjige, i dozvoljava samo ispravne podatke.

**Opšte upute.** .NET 10, EF Core paketi verzije `10.0.*`. Svaka klasa je u svom fajlu, u folderu i namespaceu svog sloja. Podaci se čitaju LINQ-om, bez SQL-a u kodu.

**A. Model sloj (`Models`)**

1. Apstraktna klasa `Publikacija`: `Id` (`int`), `Naslov` (`string`). Nema svoju tabelu.
2. `Knjiga` nasljeđuje `Publikacija` i dodaje: `Godina` (`int`), `AutorId` (`int`, strani ključ), `Autor`.
3. `Autor`: `Id` (`int`), `Ime` (`string`), `Knjige` (`List<Knjiga>`). Jedan autor ima više knjiga.
4. Delegat `KnjigaFormatter`: prima `Knjiga`, vraća `string`.

![ER dijagram: tabela Autori (Id, Ime) i tabela Knjige (Id, Naslov, Godina, AutorId). Knjige.AutorId je strani ključ na Autori.Id, veza jedan prema više.](Images/er-dijagram.svg)

`PK` je primarni, a `FK` strani ključ. Svojstva `Knjige` i `Autor` iz modela nisu kolone, pa ih na dijagramu baze nema. Nema ni tabele `Publikacije`: naslijeđeni `Id` i `Naslov` su kolone tabele `Knjige`.

**B. EF Core i baza (`Data`)**

5. `AppDbContext` sa svojstvima `Knjige` i `Autori` (`DbSet`). Baza `biblioteka.db` podešava se u `OnConfiguring`.
6. Baza se pravi isključivo migracijom. Jedna migracija, `InitialCreate`, pravi tabele `Autori` i `Knjige` i strani ključ između njih.
7. `PocetniPodaci` sa statičkom metodom `Dodaj(AppDbContext db)`: ako nema nijednog autora, upisuje dva autora i tri knjige.

**C. Repository sloj (`Repositories`)**

8. Interfejs `IRepository<T>`: `List<T> GetAll()`, `T? GetById(int id)`, `void Add(T entitet)`, `void Update(T entitet)`, `void Delete(T entitet)`.
9. Klasa `Repository<T>` implementira interfejs za bilo koji entitet. Svaka izmjena se odmah sprema u bazu.
10. `KnjigaRepository` nasljeđuje `Repository<Knjiga>`. Knjige se uvijek čitaju zajedno sa autorom.

**D. Service sloj (`Services`)**

11. Interfejs `IAppService` je zadan. Prekopirajte ga u `Services/IAppService.cs`, a potpise ne mijenjajte:

```csharp
using Biblioteka.Models;

namespace Biblioteka.Services;

interface IAppService
{
    List<Knjiga> Sve();
    Dictionary<string, int> BrojPoAutoru();
    Knjiga Dodaj(string naslov, int godina, int autorId);
    void Obrisi(int id);
    Autor DodajAutora(string ime);
    void ObrisiAutora(int id);
}
```

12. `AppService` implementira `IAppService`. Kroz konstruktor prima `IRepository<Knjiga>` i `IRepository<Autor>`, i odmah puni `Dictionary<int, Autor>` svim autorima (ključ je `Id`). Rječnik uvijek mora odgovarati bazi.
13. `Dodaj` sprema i vraća novu knjigu. Prije upisa provjerava:
    - naslov je prazan ili samo razmaci: `ArgumentException`,
    - godina je manja od 1 ili veća od tekuće: `ArgumentOutOfRangeException`,
    - autora nema u rječniku: `KeyNotFoundException`.
14. `DodajAutora` sprema i vraća novog autora. Prazno ime ili samo razmaci: `ArgumentException`.
15. `Obrisi` briše knjigu, a `ObrisiAutora` autora i sve njegove knjige. Ako traženi `id` ne postoji: `KeyNotFoundException`.

**E. LINQ upiti**

16. `Sve` vraća sve knjige sa autorom, sortirane po naslovu.
17. `BrojPoAutoru` vraća broj knjiga za svako ime autora.

**F. Predaja i očekivani rezultat**

18. `Program.cs` koristi servis kroz tip `IAppService`. Ispiše knjige u punom i kratkom formatu (dvije lambde tipa `KnjigaFormatter`) i broj knjiga po autoru, doda autora i njegovu knjigu, pokaže svih šest odbijenih slučajeva iz zahtjeva 13-15, pa obriše dodano. Drugo pokretanje daje isti ispis:

```
Derviš i smrt (1966) - Meša Selimović
Na Drini ćuprija (1945) - Ivo Andrić
Prokleta avlija (1954) - Ivo Andrić
Derviš i smrt
Na Drini ćuprija
Prokleta avlija
Meša Selimović: 1
Ivo Andrić: 2
Dodano: Bašta sljezove boje (1970) - Branko Ćopić, ukupno 4
ArgumentException: Naslov je obavezan. (Parameter 'naslov')
ArgumentOutOfRangeException: Godina nije ispravna. (Parameter 'godina')
KeyNotFoundException: Autor 999 ne postoji.
KeyNotFoundException: Knjiga 999 ne postoji.
ArgumentException: Ime je obavezno. (Parameter 'ime')
KeyNotFoundException: Autor 999 ne postoji.
Obrisano, ukupno 3
```

19. Predaje se folder projekta zajedno sa `Migrations`, a bez `bin`, `obj` i fajla `.db`.

---

## 3. Implementacija

Gradimo sloj po sloj, istim redom kao zahtjevi: prvo svi modeli, zatim ih `AppDbContext` poveže sa bazom, pa repozitoriji i servis. Svaki fajl pišemo jednom, odmah u konačnom obliku. Samo se `Program.cs` mijenja usput.

> [!TIP]
> **Preporuka: poslije svakog koraka napravite git commit.** Ako nešto pokvarite, vratite se na zadnji korak koji radi:
>
> - `git status` i `git diff` pokažu šta ste mijenjali od zadnjeg commita.
> - `git restore .` vrati izmijenjene i obrisane fajlove na zadnji commit. **Nespremljene izmjene se time trajno gube.** Nove fajlove ne dira, njih obrišite sami.
> - `git log --oneline` ispiše sve commite.
>
> Baza nije u gitu. Nju obrišite i ponovo napravite sa `dotnet ef database update`.

### Korak 1: modeli

**Rješava:** zahtjeve 1, 2, 3 i 4. _Knjiga: veze u 12.12, str. 550-555; delegati u 7.1._

Projekat pravimo u **svom** folderu, izvan repozitorija. Paket `Design` treba alatu `dotnet ef`. Sve naredne komande pokrećemo iz foldera `Biblioteka`.

```bash
dotnet new console -n Biblioteka -f net10.0
cd Biblioteka
dotnet add package Microsoft.EntityFrameworkCore.Sqlite --version "10.0.*"
dotnet add package Microsoft.EntityFrameworkCore.Design --version "10.0.*"
dotnet new gitignore
git init
```

U fajl `.gitignore` dodajte red `*.db*`, da baza ne uđe u git. `bin` i `obj` su već u njemu.

Fajlove pravimo komandama `dotnet new class` i `dotnet new interface`. `-n` je ime tipa i fajla, a `-o` je folder, odnosno **sloj**:

```bash
dotnet new class -n Publikacija -o Models
dotnet new class -n Knjiga -o Models
dotnet new class -n Autor -o Models
dotnet new class -n KnjigaFormatter -o Models
```

U fajlu bude prazna `public class` u namespaceu `Biblioteka`, **bez sloja**. Zato cijeli sadržaj zamijenite kodom ispod, u kojem je i sloj, npr. `Biblioteka.Models`. Šablona za apstraktnu klasu i delegat nema, pa i za njih koristimo `class`. Ako fajl već postoji, komanda ga ne prepiše, nego javi grešku.

**Novi fajl `Models/Publikacija.cs`** · sloj: Models. Ovdje ide jer samo opisuje podatak, bez ijedne riječi o bazi.
```csharp
namespace Biblioteka.Models;

abstract class Publikacija
{
    public int Id { get; set; }
    public string Naslov { get; set; } = "";
}
```

`Publikacija` je apstraktna jer ne postoji "samo publikacija", nego uvijek nešto konkretno, kao knjiga, pa se `new Publikacija()` ne kompajlira.

**Novi fajl `Models/Knjiga.cs`** · sloj: Models. `Id` i `Naslov` nasljeđuje.
```csharp
namespace Biblioteka.Models;

class Knjiga : Publikacija
{
    public int Godina { get; set; }
    public int AutorId { get; set; }
    public Autor Autor { get; set; } = null!;
}
```

**Novi fajl `Models/Autor.cs`** · sloj: Models. Ne nasljeđuje `Publikacija`, jer autor nije publikacija.
```csharp
namespace Biblioteka.Models;

class Autor
{
    public int Id { get; set; }
    public string Ime { get; set; } = "";
    public List<Knjiga> Knjige { get; set; } = [];
}
```

Ovo je veza **jedan prema više** (1:N): jedan autor ima više knjiga, a knjiga jednog autora. Opisuju je tri svojstva:

- `Knjiga.AutorId` je **strani ključ**, kolona u tabeli `Knjige` u kojoj piše `Id` autora.
- `Knjiga.Autor` i `Autor.Knjige` su **navigacijska svojstva**: vode do povezanih objekata i nemaju kolonu.

`null!` uz `Autor` kaže kompajleru da vrijednost nećemo zadati ovdje, nego je popunjava EF Core.

**Novi fajl `Models/KnjigaFormatter.cs`** · sloj: Models. Ovdje ide jer govori samo o knjizi, a ne zna ni za bazu ni za konzolu. Umjesto klase iz šablona pišemo delegat.
```csharp
namespace Biblioteka.Models;

delegate string KnjigaFormatter(Knjiga knjiga);
```

**Delegat** je tip čija je vrijednost metoda, ovdje svaka koja primi knjigu i vrati tekst. Koristimo ga u koraku 5, za ispis.

```bash
dotnet build
```

Mora proći bez grešaka. `Knjiga` i `Autor` koriste jedno drugo, pa se projekat builda tek kad postoje oba fajla. Korak je gotov, pa ga spremimo:

```bash
git add .
git commit -m "Korak 1: modeli"
```

Ako git pri prvom commitu traži ime i email, zadajte ih sa `git config --global user.name "Ime Prezime"` i `git config --global user.email "email"`, pa ponovite commit.

### Korak 2: kontekst i migracija

**Rješava:** zahtjeve 5 i 6. _Knjiga: 12.8-12.9, str. 545-547; migracije u 12.11, str. 549-550._

Modeli su zasad obične klase. Sa bazom ih povezuje kontekst:

```bash
dotnet new class -n AppDbContext -o Data
```

**Novi fajl `Data/AppDbContext.cs`** · sloj: Data. Ovdje ide jer jedini zna koja je baza i gdje se nalazi.
```csharp
using Biblioteka.Models;
using Microsoft.EntityFrameworkCore;

namespace Biblioteka.Data;

class AppDbContext : DbContext
{
    public DbSet<Knjiga> Knjige => Set<Knjiga>();
    public DbSet<Autor> Autori => Set<Autor>();

    protected override void OnConfiguring(DbContextOptionsBuilder opcije)
    {
        opcije.UseSqlite("Data Source=biblioteka.db");
    }
}
```

Jedan `DbSet` je jedna tabela. Kolone nismo opisali, EF Core ih zaključi po **konvencijama**: `Id` je primarni ključ i dodjeljuje ga baza, a `AutorId` uz svojstvo `Autor` je strani ključ. Za `Publikacija` ne pravimo `DbSet`, pa nema ni tabele: `Id` i `Naslov` završe u tabeli `Knjige`.

Bazu pravimo migracijom. Prvo provjerimo stanje **prije migracije**: postoji li fajl baze i šta je u njemu.

```bash
ls | rg "\.db"
sqlite3 -readonly biblioteka.db ".tables"
```
```
Error: unable to open database "biblioteka.db": unable to open database file
```

`rg` ne ispiše ništa, dakle fajla nema, a `sqlite3` to potvrdi greškom. Na Linuxu i macOS-u umjesto `rg` može i `grep`. Opcija `-readonly` je važna: bez nje `sqlite3` sam napravi praznu bazu. Sada pravimo migraciju:

```bash
dotnet ef migrations add InitialCreate
```

**Generisani folder `Migrations/`** · sloj: Data. Pravi ga alat, pa ga ne kucamo, ali se commituje jer opisuje bazu. Pogledajte metodu `Up` u fajlu `..._InitialCreate.cs`: pravi obje tabele, prvo `Autori`, jer `Knjige` imaju strani ključ na nju. Baze i dalje nema: `migrations add` samo napiše kod, a bazu napravi tek `database update`. Zato poslije njega ponovimo provjeru:

```bash
dotnet ef database update
ls | rg "\.db"
sqlite3 biblioteka.db ".tables"
sqlite3 biblioteka.db "SELECT * FROM __EFMigrationsHistory;"
```
```
...
Applying migration '20261227163449_InitialCreate'.
Done.
biblioteka.db
Autori     Knjige     __EFMigrationsHistory     __EFMigrationsLock
20261227163449_InitialCreate|10.0.16
```

Red u tabeli `__EFMigrationsHistory` je dokaz da je migracija primijenjena. Broj ispred imena je vrijeme nastanka, pa je kod vas drugačiji. U PowerShellu red sa `biblioteka.db` sadrži i datum i veličinu fajla. Ostaju šema i strani ključ:

```bash
sqlite3 biblioteka.db ".schema Knjige"
sqlite3 -box biblioteka.db "PRAGMA foreign_key_list(Knjige);"
```
```
CREATE TABLE "Knjige" (
    "Id" INTEGER NOT NULL CONSTRAINT "PK_Knjige" PRIMARY KEY AUTOINCREMENT,
    "Godina" INTEGER NOT NULL,
    "AutorId" INTEGER NOT NULL,
    "Naslov" TEXT NOT NULL,
    CONSTRAINT "FK_Knjige_Autori_AutorId" FOREIGN KEY ("AutorId") REFERENCES "Autori" ("Id") ON DELETE CASCADE
);
CREATE INDEX "IX_Knjige_AutorId" ON "Knjige" ("AutorId");
╭────┬─────┬────────┬─────────┬────┬───────────┬───────────┬───────╮
│ id │ seq │ table  │  from   │ to │ on_update │ on_delete │ match │
╞════╪═════╪════════╪═════════╪════╪═══════════╪═══════════╪═══════╡
│  0 │   0 │ Autori │ AutorId │ Id │ NO ACTION │ CASCADE   │ NONE  │
╰────┴─────┴────────┴─────────┴────┴───────────┴───────────┴───────╯
```

`Knjige.AutorId` pokazuje na `Autori.Id`, a brisanje autora briše i njegove knjige (`CASCADE`). Knjigu čiji autor ne postoji baza odbije: `FOREIGN KEY constraint failed`.

<details>
<summary>Opcionalno: ER dijagram u terminalu (dbsketch)</summary>

`sqlite3` ne crta dijagrame, ali može alat `dbsketch`. Treba mu Python, a za vježbu nije obavezan:

```bash
pip install dbsketch
```

PowerShell:

```powershell
[Console]::OutputEncoding = [Text.Encoding]::UTF8
(sqlite3 biblioteka.db ".schema Autori" ".schema Knjige") -replace " AUTOINCREMENT" |
  dbsketch --sql
```

Git Bash, Linux i macOS:

```bash
sqlite3 biblioteka.db ".schema Autori" ".schema Knjige" | sed 's/ AUTOINCREMENT//' |
  dbsketch --sql
```
```
                ╭─────────────────╮
                │     Knjige      │
╭────────────╮  ├─────────────────┤
│   Autori   │  │·Id      INTEGER │
├────────────┤  │ Godina  INTEGER │
│·Id INTEGER ├──┤ AutorId INTEGER │
│ Ime   TEXT │  │ Naslov     TEXT │
╰────────────╯  ╰─────────────────╯
```

Tačka označava primarni ključ, a linija vezu `AutorId` i `Autori.Id`. Alat ne poznaje SQLite, pa `AUTOINCREMENT` izbacujemo, inače javi `error: undefined`. Uporedite sa ER dijagramom iz zadatka.

</details>

SQL nam služi **samo za provjeru**, u kodu ostajemo na LINQ-u. Isto radi i interaktivno: `sqlite3 biblioteka.db`, pa `.tables`, `.headers on`, `.mode box`, SQL koji završava sa `;`, i `.quit` za izlaz.

> [!warning]
> **Zamka: prazna baza.** Ako fajl ne postoji, `sqlite3` bez `-readonly` ne javlja grešku, nego napravi novu praznu bazu. Zato prazan `.tables` može značiti i da ste u **pogrešnom folderu**. Isto važi za program: putanja `biblioteka.db` je relativna, pa dugme Run u okruženju može tražiti bazu u `bin/Debug/net10.0/` i javiti `no such table`. Zato koristimo `dotnet run` iz foldera projekta.

> [!warning]
> **`EnsureCreated` iz knjige ne miješamo sa migracijama.** On pravi tabele bez upisa u historiju, pa migracija poslije pukne: `table "Knjige" already exists`.

```bash
git add .
git commit -m "Korak 2: kontekst i migracija"
```

### Korak 3: podaci kroz kontekst

**Rješava:** zahtjev 7 i pripremu za 8-10. Operacije prvo probamo direktno nad kontekstom, da vidimo šta će repozitorij kasnije raditi. _Knjiga: 12.9, str. 545-547; `Include` u 12.12-12.13, str. 550-555._

```bash
dotnet new class -n PocetniPodaci -o Data
```

**Novi fajl `Data/PocetniPodaci.cs`** · sloj: Data. Ovdje ide jer puni bazu direktno kroz kontekst.
```csharp
using Biblioteka.Models;

namespace Biblioteka.Data;

static class PocetniPodaci
{
    public static void Dodaj(AppDbContext db)
    {
        if (db.Autori.Any())
            return;

        var andric = new Autor { Ime = "Ivo Andrić" };
        andric.Knjige.Add(new Knjiga { Naslov = "Na Drini ćuprija", Godina = 1945 });
        andric.Knjige.Add(new Knjiga { Naslov = "Prokleta avlija", Godina = 1954 });

        var selimovic = new Autor { Ime = "Meša Selimović" };
        selimovic.Knjige.Add(new Knjiga { Naslov = "Derviš i smrt", Godina = 1966 });

        db.Autori.AddRange(andric, selimovic);
        db.SaveChanges();
    }
}
```

**Zamijenite cijeli fajl `Program.cs`** · sloj: ulaz u program. Ostaje u korijenu projekta jer spaja sve slojeve, a ne pripada nijednom.
```csharp
using Biblioteka.Data;
using Biblioteka.Models;
using Microsoft.EntityFrameworkCore;

using var db = new AppDbContext();

PocetniPodaci.Dodaj(db);
```

```bash
dotnet run
sqlite3 -box biblioteka.db "SELECT * FROM Knjige;"
```
```
╭────┬────────┬─────────┬──────────────────╮
│ Id │ Godina │ AutorId │      Naslov      │
╞════╪════════╪═════════╪══════════════════╡
│  1 │   1945 │       1 │ Na Drini ćuprija │
│  2 │   1954 │       1 │ Prokleta avlija  │
│  3 │   1966 │       2 │ Derviš i smrt    │
╰────┴────────┴─────────┴──────────────────╯
```

Dodali smo samo autore, a sa njima su spremljene i knjige iz njihovih lista. Ni `AutorId` nismo upisali: popunio ga je EF Core. Drugo pokretanje ne dodaje ništa, jer autori već postoje.

**Dodavanje, izmjena i brisanje.** Dodamo knjigu sa namjerno pogrešnom godinom, ispravimo je, pa knjigu obrišemo:

**Dodajte na kraj fajla `Program.cs`** · sloj: ulaz u program
```csharp

Autor andric = db.Autori.First(a => a.Ime == "Ivo Andrić");
var hronika = new Knjiga { Naslov = "Travnička hronika", Godina = 1954, Autor = andric };
db.Knjige.Add(hronika);
Console.WriteLine($"Poslije Add: Id = {hronika.Id}, u bazi {db.Knjige.Count()}");
db.SaveChanges();
Console.WriteLine($"Poslije SaveChanges: Id = {hronika.Id}, u bazi {db.Knjige.Count()}");

hronika.Godina = 1945;
Console.WriteLine($"Poslije izmjene: {db.Entry(hronika).State}");
db.SaveChanges();

db.Knjige.Remove(hronika);
db.SaveChanges();
Console.WriteLine($"Poslije brisanja: u bazi {db.Knjige.Count()}");
```

```bash
dotnet run
```
```
Poslije Add: Id = 0, u bazi 3
Poslije SaveChanges: Id = 4, u bazi 4
Poslije izmjene: Modified
Poslije brisanja: u bazi 3
```

- `Add` samo **zapamti** objekat. Tek `SaveChanges` pošalje SQL, i tada objekat dobije `Id`. Isto važi za `Remove`.
- Komande "izmijeni" nema: kontekst **prati** objekte koje je pročitao ili spremio i sam primijeti razliku (`Modified`).
- Pri svakom novom pokretanju `Id` je veći, jer baza stare brojeve ne koristi ponovo.

**Čitanje sa autorom.** Povezane podatke EF Core **ne učitava sam**. Šta nam treba, kažemo sa `Include`:

**Dodajte na kraj fajla `Program.cs`** · sloj: ulaz u program
```csharp

var upit = db.Knjige.Include(k => k.Autor).OrderBy(k => k.Naslov);
foreach (Knjiga k in upit)
{
    Console.WriteLine($"{k.Naslov} ({k.Godina}) - {k.Autor.Ime}");
}
Console.WriteLine(upit.ToQueryString());
```

```bash
dotnet run
```
```
...
Derviš i smrt (1966) - Meša Selimović
Na Drini ćuprija (1945) - Ivo Andrić
Prokleta avlija (1954) - Ivo Andrić
SELECT "k"."Id", "k"."AutorId", "k"."Godina", "k"."Naslov", "a"."Id", "a"."Ime"
FROM "Knjige" AS "k"
INNER JOIN "Autori" AS "a" ON "k"."AutorId" = "a"."Id"
ORDER BY "k"."Naslov"
```

`ToQueryString` pokaže SQL koji EF Core šalje: `Include` je postao `JOIN`, a `OrderBy` je postao `ORDER BY`. **Probajte bez `Include`:** već kod prve knjige `k.Autor` ostane `null` i program pukne sa `NullReferenceException`. Pazite: kod liste greške nema, `autor.Knjige` bi bila samo prazna. Zatim vratite `Include`.

Isti `JOIN` u terminalu:

```bash
sqlite3 -box biblioteka.db "SELECT k.Naslov, a.Ime FROM Knjige AS k JOIN Autori AS a ON k.AutorId = a.Id ORDER BY k.Naslov;"
```
```
╭──────────────────┬────────────────╮
│      Naslov      │      Ime       │
╞══════════════════╪════════════════╡
│ Derviš i smrt    │ Meša Selimović │
│ Na Drini ćuprija │ Ivo Andrić     │
│ Prokleta avlija  │ Ivo Andrić     │
╰──────────────────┴────────────────╯
```

```bash
git add .
git commit -m "Korak 3: podaci kroz kontekst"
```

### Korak 4: repozitorij

**Rješava:** zahtjeve 8, 9 i 10. _Knjiga: 6.6, Kod 6.16, str. 224-225._

`Program.cs` sada sam piše upite, a po našoj tabeli slojeva to ne smije. Pet operacija je isto za svaki entitet, pa ih pišemo jednom, generički.

```bash
dotnet new interface -n IRepository -o Repositories
dotnet new class -n Repository -o Repositories
dotnet new class -n KnjigaRepository -o Repositories
```

Ime u komandi je bez `<T>`, a `<T>` dodajemo u kodu.

**Novi fajl `Repositories/IRepository.cs`** · sloj: Repositories. Ovdje ide jer opisuje čitanje i spremanje, a servis će znati samo za ovaj interfejs.
```csharp
namespace Biblioteka.Repositories;

interface IRepository<T> where T : class
{
    List<T> GetAll();
    T? GetById(int id);
    void Add(T entitet);
    void Update(T entitet);
    void Delete(T entitet);
}
```

**Novi fajl `Repositories/Repository.cs`** · sloj: Repositories
```csharp
using Biblioteka.Data;

namespace Biblioteka.Repositories;

class Repository<T>(AppDbContext db) : IRepository<T> where T : class
{
    protected AppDbContext Db { get; } = db;

    public virtual List<T> GetAll() => Db.Set<T>().ToList();

    public virtual T? GetById(int id) => Db.Set<T>().Find(id);

    public void Add(T entitet)
    {
        Db.Set<T>().Add(entitet);
        Db.SaveChanges();
    }

    public void Update(T entitet)
    {
        Db.Set<T>().Update(entitet);
        Db.SaveChanges();
    }

    public void Delete(T entitet)
    {
        Db.Set<T>().Remove(entitet);
        Db.SaveChanges();
    }
}
```

`Db.Set<T>()` je `DbSet` za bilo koji entitet: `Set<Autor>()` je isto što i `Autori`. `Find` traži po ključu i vraća `null` ako reda nema. Za autore je to dovoljno, a knjige želimo uvijek sa autorom:

**Novi fajl `Repositories/KnjigaRepository.cs`** · sloj: Repositories
```csharp
using Biblioteka.Data;
using Biblioteka.Models;
using Microsoft.EntityFrameworkCore;

namespace Biblioteka.Repositories;

class KnjigaRepository(AppDbContext db) : Repository<Knjiga>(db)
{
    public override List<Knjiga> GetAll() =>
        Db.Knjige.Include(k => k.Autor).OrderBy(k => k.Naslov).ToList();

    public override Knjiga? GetById(int id) =>
        Db.Knjige.Include(k => k.Autor).FirstOrDefault(k => k.Id == id);
}
```

**Zamijenite cijeli fajl `Program.cs`** · sloj: ulaz u program. Upiti i proba izmjena izlaze, ostaje samo poziv repozitorija.
```csharp
using Biblioteka.Data;
using Biblioteka.Models;
using Biblioteka.Repositories;

using var db = new AppDbContext();

PocetniPodaci.Dodaj(db);

var knjige = new KnjigaRepository(db);
foreach (Knjiga k in knjige.GetAll())
{
    Console.WriteLine($"{k.Naslov} ({k.Godina}) - {k.Autor.Ime}");
}
```

```bash
dotnet run
```
```
Derviš i smrt (1966) - Meša Selimović
Na Drini ćuprija (1945) - Ivo Andrić
Prokleta avlija (1954) - Ivo Andrić
```

Iste tri knjige kao u koraku 3, a upit je sada na svom mjestu.

```bash
git add .
git commit -m "Korak 4: repozitorij"
```

### Korak 5: servis, rječnik i završni program

**Rješava:** zahtjeve 11-18. _Knjiga: 5.10.2, Kod 5.27, str. 191-192._

```bash
dotnet new interface -n IAppService -o Services
dotnet new class -n AppService -o Services
```

**Novi fajl `Services/IAppService.cs`** · sloj: Services. Ovdje ide jer opisuje šta aplikacija nudi. Prekopirajte ga iz zadatka (zahtjev 11).

**Novi fajl `Services/AppService.cs`** · sloj: Services. Sadrži pravila, koja bi važila i da podatke čuvamo u fajlu umjesto u bazi.
```csharp
using Biblioteka.Models;
using Biblioteka.Repositories;

namespace Biblioteka.Services;

class AppService(IRepository<Knjiga> knjige, IRepository<Autor> autori) : IAppService
{
    private readonly Dictionary<int, Autor> autoriPoId = autori.GetAll().ToDictionary(a => a.Id);

    public List<Knjiga> Sve() => knjige.GetAll();

    public Dictionary<string, int> BrojPoAutoru() =>
        knjige.GetAll().CountBy(k => k.Autor.Ime).ToDictionary();

    public Knjiga Dodaj(string naslov, int godina, int autorId)
    {
        if (string.IsNullOrWhiteSpace(naslov))
            throw new ArgumentException("Naslov je obavezan.", nameof(naslov));
        if (godina < 1 || godina > DateTime.Today.Year)
            throw new ArgumentOutOfRangeException(nameof(godina), "Godina nije ispravna.");
        if (!autoriPoId.TryGetValue(autorId, out Autor? autor))
            throw new KeyNotFoundException($"Autor {autorId} ne postoji.");

        var knjiga = new Knjiga { Naslov = naslov, Godina = godina, Autor = autor };
        knjige.Add(knjiga);
        return knjiga;
    }

    public void Obrisi(int id)
    {
        Knjiga knjiga = knjige.GetById(id)
            ?? throw new KeyNotFoundException($"Knjiga {id} ne postoji.");
        knjige.Delete(knjiga);
    }

    public Autor DodajAutora(string ime)
    {
        if (string.IsNullOrWhiteSpace(ime))
            throw new ArgumentException("Ime je obavezno.", nameof(ime));

        var autor = new Autor { Ime = ime };
        autori.Add(autor);
        autoriPoId.Add(autor.Id, autor);
        return autor;
    }

    public void ObrisiAutora(int id)
    {
        if (!autoriPoId.TryGetValue(id, out Autor? autor))
            throw new KeyNotFoundException($"Autor {id} ne postoji.");

        autori.Delete(autor);
        autoriPoId.Remove(id);
    }
}
```

- **Rječnik** je kopija autora u memoriji, napunjena čim se servis napravi. Autora nađe po ključu, bez upita u bazu. Kopija se ne osvježava sama, pa je mijenjamo odmah poslije baze: bez reda `autoriPoId.Add(...)` novi autor bi bio u bazi, a `Dodaj` bi javio da ne postoji.
- **Redoslijed** u `DodajAutora` je bitan: `Id` postoji tek poslije upisa u bazu.
- Nigdje nema `using Biblioteka.Data`: servis ne zna za EF Core. `BrojPoAutoru` zato broji u memoriji (`CountBy`, vježba 12), što je za malu biblioteku u redu.

Sada `Program.cs` umjesto repozitorija koristi servis, a ispis ide kroz delegat iz koraka 1:

**Izmijenite fajl `Program.cs`** · sloj: ulaz u program
```diff
 using Biblioteka.Repositories;
+using Biblioteka.Services;
 
 using var db = new AppDbContext();
 
 PocetniPodaci.Dodaj(db);
 
-var knjige = new KnjigaRepository(db);
-foreach (Knjiga k in knjige.GetAll())
+IAppService servis = new AppService(new KnjigaRepository(db), new Repository<Autor>(db));
+
+KnjigaFormatter puniFormat = k => $"{k.Naslov} ({k.Godina}) - {k.Autor.Ime}";
+KnjigaFormatter kratkiFormat = k => k.Naslov;
+
+void Ispisi(KnjigaFormatter format)
 {
-    Console.WriteLine($"{k.Naslov} ({k.Godina}) - {k.Autor.Ime}");
+    foreach (Knjiga k in servis.Sve())
+        Console.WriteLine(format(k));
 }
+
+Ispisi(puniFormat);
+Ispisi(kratkiFormat);
```

```bash
dotnet run
```
```
Derviš i smrt (1966) - Meša Selimović
Na Drini ćuprija (1945) - Ivo Andrić
Prokleta avlija (1954) - Ivo Andrić
Derviš i smrt
Na Drini ćuprija
Prokleta avlija
```

`Ispisi` prolazi kroz knjige, a kako red izgleda kaže joj lambda koju dobije. Za novi format dodamo jednu lambdu, a `Ispisi` ne diramo.

**Dodajte na kraj fajla `Program.cs`** · sloj: ulaz u program
```csharp

foreach (var (ime, broj) in servis.BrojPoAutoru())
{
    Console.WriteLine($"{ime}: {broj}");
}

Autor autor = servis.DodajAutora("Branko Ćopić");
Knjiga nova = servis.Dodaj("Bašta sljezove boje", 1970, autor.Id);
Console.WriteLine($"Dodano: {puniFormat(nova)}, ukupno {servis.Sve().Count}");

Action[] pokusaji =
[
    () => servis.Dodaj("", 1970, autor.Id),
    () => servis.Dodaj("Prolom", 3000, autor.Id),
    () => servis.Dodaj("Prolom", 1952, 999),
    () => servis.Obrisi(999),
    () => servis.DodajAutora(" "),
    () => servis.ObrisiAutora(999),
];
foreach (Action pokusaj in pokusaji)
{
    try
    {
        pokusaj();
    }
    catch (Exception ex)
    {
        Console.WriteLine($"{ex.GetType().Name}: {ex.Message}");
    }
}

servis.Obrisi(nova.Id);
servis.ObrisiAutora(autor.Id);
Console.WriteLine($"Obrisano, ukupno {servis.Sve().Count}");
```

```bash
dotnet run
```

Novom autoru smo odmah dodali knjigu, jer je već u rječniku. Uporedite ispis sa očekivanim rezultatom u zadatku, pa pokrenite program još jednom: mora biti isti, jer na kraju brišemo ono što smo dodali.

```bash
git add .
git commit -m "Korak 5: servis i program"
```

**Zašto `IAppService`?** `Program.cs` zna samo šta servis nudi, a ne kako to radi, pa `AppService` možemo zamijeniti drugom klasom bez izmjene ostatka programa. Isto tako servis prima `IRepository<T>`, a ne pravi repozitorije sam. To je **ubacivanje zavisnosti** (dependency injection). Zasad objekte pravimo i spajamo ručno, u jednom redu sa `new`. Na vježbi 14 to preuzima **DI kontejner**: tražit ćemo `IAppService`, a on će napraviti `AppService`.

---

## 4. Samostalni rad i pitanja

### Posudba knjiga

Nastavite na završenu `Biblioteku`. Kod svakog fajla sami odredite sloj.

1. Entitet `Posudba`: `Id`, `Clan` (`string`), `DatumPosudbe` (`DateOnly`), `DatumVracanja` (`DateOnly?`, `null` dok knjiga nije vraćena), `KnjigaId` i `Knjiga`.
2. `DbSet<Posudba> Posudbe` i migracija `DodanaPosudba`. To je druga migracija: mijenja bazu koja već postoji, a knjige i autori u njoj ostaju. Provjerite je sa `sqlite3`.
3. `PosudbaRepository`, koji posudbe čita zajedno sa knjigom.
4. `PosudbaService`: `Aktivne()`, `Posudi(int knjigaId, string clan)` i `Vrati(int knjigaId)`. Prazno ime člana: `ArgumentException`. Nepostojeća knjiga: `KeyNotFoundException`. Posudba već posuđene ili vraćanje neposuđene knjige: `InvalidOperationException`.

Rješenje je projekat [Posudbe](Posudbe/Program.cs). Pokretanje iz njegovog foldera: `dotnet build`, `dotnet ef database update`, `dotnet run`. Bez prvog `dotnet build` nakon kloniranja `dotnet ef` javlja `NETSDK1004`.

### Pitanja za provjeru

1. Šta radi `Add`, a šta `SaveChanges`? Kada objekat dobije `Id`?
2. Šta je strani ključ, a šta navigacijsko svojstvo?
3. Šta se desi ako zaboravite `Include`?
4. Kako u terminalu dokazati da je migracija primijenjena, i zašto prazan `.tables` nije dokaz da nije?
5. U koji sloj ide pravilo "posuđena knjiga se ne može posuditi ponovo", a u koji "knjige se vraćaju sortirane"?
6. Zašto servis prima `IRepository<T>`, a ne `AppDbContext`?
7. Zašto je `Publikacija` apstraktna i gdje su njene kolone?
8. Šta se desi ako `DodajAutora` ne ažurira rječnik?
9. Šta dobijamo time što `Ispisi` prima `KnjigaFormatter`?

<details>
<summary>Odgovori</summary>

1. `Add` samo zapamti objekat, a `SaveChanges` ga upiše u bazu. Tada dobije `Id`.
2. Strani ključ (`AutorId`) je kolona sa ključem povezanog reda. Navigacijsko svojstvo (`Autor`) vodi do povezanog objekta i nema kolonu.
3. Referenca ostane `null`, pa njeno korištenje baca `NullReferenceException`. Lista ostane prazna, bez greške.
4. U `__EFMigrationsHistory` mora biti red sa imenom migracije. Prazan `.tables` može značiti i da je otvoren pogrešan fajl, jer `sqlite3` tada napravi novu praznu bazu.
5. Prvo je pravilo, pa ide u `Services`. Drugo je način čitanja, pa ide u `Repositories`.
6. Tako ne zna za EF Core i možemo ga testirati bez baze.
7. Postoje samo konkretne publikacije, npr. knjiga. Nema `DbSet` ni tabelu, pa su `Id` i `Naslov` u tabeli `Knjige`.
8. Autor je u bazi, ali `Dodaj` ga ne nađe u rječniku i baci `KeyNotFoundException`, sve do novog pokretanja.
9. Isti ispis radi za svaki format. Novi format je nova lambda, bez izmjene metode.

</details>

### Izvori

- Dželihodžić, Hadžajlić, Tabak - _Objektno-orijentisano programiranje u C#_, poglavlja 5, 6, 7 i 12 (2. izdanje). Za N:N veze i Fluent API vidi 12.10 i 12.12.
- Entity Framework Core: https://learn.microsoft.com/en-us/ef/core/
- SQLite Command Line Shell: https://sqlite.org/cli.html

# OOPJ - Vježbe

_Univerzitet u Zenici - Politehnički fakultet_

Materijali za vježbe iz predmeta **Objektno-orijentisani programski jezici (OOPJ)**. Vježbe prate udžbenik iz [literature](#literatura). Ovaj repozitorij obuhvata **vježbe 9-15** (druga polovina semestra); prvih osam vježbi vodio je asistent Tabak (do odjeljka 7.1 Delegati), a ovdje nastavljamo od odjeljka 7.2.

## Nastavnički tim

| Uloga    | Ime                        |
| -------- | -------------------------- |
| Profesor | doc. dr. Adnan Dželihodžić |
| Asistent | mr. viši as. Edin Tabak    |
| Asistent | Safet Imamović, s.i.p.     |
| Asistent | Imad Buljić, s.i.p.        |

## Vježbe

| #   | Vježba                                                                            | Poglavlje knjige       | Kod                                                                                          |
| --- | --------------------------------------------------------------------------------- | ---------------------- | -------------------------------------------------------------------------------------------- |
| 09  | [Događaji i lambda izrazi](09-Vjezbe/09%20-%20Dogadjaji%20i%20lambda%20izrazi.md) | 7.2-7.3 (str. 258-274) | [Dogadjaji](09-Vjezbe/Dogadjaji), [Lambde](09-Vjezbe/Lambde), [Narudzbe](09-Vjezbe/Narudzbe) |
| 10  | [Izuzeci, nullable tipovi i metode proširenja](10-Vjezbe/10%20-%20Izuzeci,%20nullable%20i%20metode%20prosirenja.md) | 7.7, 8.2-8.4 (str. 281-337) | [Izuzeci](10-Vjezbe/Izuzeci), [Ocjene](10-Vjezbe/Ocjene), [NullableDemo](10-Vjezbe/NullableDemo), [Prosirenja](10-Vjezbe/Prosirenja), [StablaIAnonimniTipovi](10-Vjezbe/StablaIAnonimniTipovi) |
| 11  | [N-torke, zapisi, obrasci i kolekcije](11-Vjezbe/11%20-%20N-torke,%20zapisi,%20obrasci%20i%20kolekcije.md) | 8.5-8.7, 10 (str. 338-361, 434-478) | [NTorke](11-Vjezbe/NTorke), [Zapisi](11-Vjezbe/Zapisi), [Obrasci](11-Vjezbe/Obrasci), [Kolekcije](11-Vjezbe/Kolekcije), [Statistika](11-Vjezbe/Statistika), [Evidencija](11-Vjezbe/Evidencija), [Postfiks](11-Vjezbe/Postfiks) |
| 12  | [LINQ i asinhrono programiranje](12-Vjezbe/12%20-%20LINQ%20i%20asinhrono%20programiranje.md) | 12.1-12.7, 11.1-11.7 (str. 524-545, 479-502) | [Linq](12-Vjezbe/Linq), [Prodavnica](12-Vjezbe/Prodavnica), [Asinhrono](12-Vjezbe/Asinhrono), [Preuzimanja](12-Vjezbe/Preuzimanja), [Fajlovi](12-Vjezbe/Fajlovi) |
| 13  | [EF Core, repozitorij i servis](13-Vjezbe/13%20-%20EF%20Core,%20repozitorij%20i%20servis.md) | 12.8-12.13, 6.6, 5.10.2 (str. 545-555, 224-225, 191-192) | [Biblioteka](13-Vjezbe/Biblioteka), [Posudbe](13-Vjezbe/Posudbe) |

## Preuzimanje i pokretanje

Klonirajte repozitorij (potreban je [Git](https://git-scm.com/downloads)):

```bash
git clone https://github.com/SafetImamovic/OOPJ-Vjezbe-2026-27.git
cd OOPJ-Vjezbe-2026-27
```

Bez Gita: na GitHubu kliknite **Code → Download ZIP** i raspakujte arhivu.

Pokretanje primjera, npr. iz vježbe 09:

```bash
cd 09-Vjezbe/Dogadjaji
dotnet run
```

Nove vježbe se dodaju svake sedmice. Da preuzmete najnovije materijale, u folderu repozitorija pokrenite:

```bash
git pull
```

> [!TIP]
> Vlastita rješenja pišite u zaseban folder ili kopiju projekta. Ako mijenjate fajlove iz repozitorija, `git pull` može javiti konflikt; tada izmjene sačuvajte sa `git stash`, pa ponovo pokrenite `git pull`.

## Kako koristiti

- Prije svake vježbe pročitajte odgovarajuće poglavlje knjige.
- Primjere koda kucajte i pokrećite sami (`dotnet run`) - ne samo čitajte.
- Svaka vježba ima svoj folder (`09-Vjezbe/`, `10-Vjezbe/`, ...) sa bilješkama i kodom rađenim na času. Svaki primjer je zaseban projekat: uđite u njegov folder i pokrenite `dotnet run`, ili otvorite `.csproj` u svom okruženju.
- Odgovori na pitanja i rješenja zadataka su sklopljeni (▶). Prvo pokušajte sami, pa tek onda otvorite rješenje.
- Blokovi **"Za one koji žele više"** nisu obavezni za vježbe.

## Potrebno

- [.NET SDK](https://dotnet.microsoft.com/en-us/download) - verzija 10 (projekti ciljaju `net10.0`). Provjerite sa `dotnet --version`.
- Razvojno okruženje po izboru (Rider, Visual Studio, VS Code, **Neovim**, **Vim**...).

## Predaja rješenja (opcionalno)

Predaja rješenja **nije obavezna** i ne utiče na ocjenu. Ako želite povratnu informaciju na svoj kod, pošaljite ga kao pull request (PR).Ja će pregledati kod i ostaviti komentare, a zatim će PR **zatvoriti bez spajanja (merge)**. Repozitorij ostaje bez studentskih rješenja, a komentari ostaju vidljivi u zatvorenom PR-u.

> [!NOTE]
> Repozitorij je javan, pa su vaš GitHub username i kod u PR-u vidljivi svima.

Jednom (potreban je GitHub nalog): na GitHubu kliknite **Fork**, pa:

```bash
git clone https://github.com/<vas-username>/OOPJ-Vjezbe-2026-27.git
cd OOPJ-Vjezbe-2026-27
git remote add upstream https://github.com/SafetImamovic/OOPJ-Vjezbe-2026-27.git
```

Za svaku vježbu napravite novu granu od najnovijih materijala:

```bash
git fetch upstream
git switch -c vjezba-09 upstream/master
```

Rješenje stavite **isključivo** u `NN-Vjezbe/Rjesenja/<vas-github-username>/` (username tačno kao na GitHubu, ista velika/mala slova), npr.:

```
09-Vjezbe/Rjesenja/<vas-github-username>/Zalihe/Zalihe.csproj
```

```bash
git add 09-Vjezbe/Rjesenja/<vas-github-username>
git commit -m "Vjezba 09: Zalihe"
git push -u origin vjezba-09
```

Na GitHubu kliknite **Compare & pull request** i popunite šablon. Automatska provjera odbija PR koji mijenja fajlove izvan vašeg foldera, i pokreće `dotnet build` za vaše projekte. Prvi PR čeka da asistent odobri pokretanje provjere.

## Literatura

Udžbenik: _[Objektno-orijentisano programiranje u C#](https://drive.google.com/file/d/147NhnQXFdNU0tCiPAq5A9dOqe3ugBGC3/view)_ (Dželihodžić, Hadžajlić, Tabak, 2. izdanje).

| #   | Poglavlje                                   | Bilješke za vježbe                                                                     |
| --- | ------------------------------------------- | -------------------------------------------------------------------------------------- |
| 7   | Delegati, događaji, lambda izrazi i izuzeci | [09 - Događaji i lambda izrazi](09-Vjezbe/09%20-%20Dogadjaji%20i%20lambda%20izrazi.md), [10 - Izuzeci, nullable i metode proširenja](10-Vjezbe/10%20-%20Izuzeci,%20nullable%20i%20metode%20prosirenja.md) |
| 8   | Napredne jezičke mogućnosti | [10 - Izuzeci, nullable i metode proširenja](10-Vjezbe/10%20-%20Izuzeci,%20nullable%20i%20metode%20prosirenja.md) (8.2-8.4), [11 - N-torke, zapisi, obrasci i kolekcije](11-Vjezbe/11%20-%20N-torke,%20zapisi,%20obrasci%20i%20kolekcije.md) (8.5-8.7) |
| 10  | Kolekcije | [11 - N-torke, zapisi, obrasci i kolekcije](11-Vjezbe/11%20-%20N-torke,%20zapisi,%20obrasci%20i%20kolekcije.md) |
| 11  | Asinhrono i konkurentno programiranje | [12 - LINQ i asinhrono programiranje](12-Vjezbe/12%20-%20LINQ%20i%20asinhrono%20programiranje.md) (11.1-11.7) |
| 12  | Pristup podacima: LINQ i EF Core | [12 - LINQ i asinhrono programiranje](12-Vjezbe/12%20-%20LINQ%20i%20asinhrono%20programiranje.md) (12.1-12.7), [13 - EF Core, repozitorij i servis](13-Vjezbe/13%20-%20EF%20Core,%20repozitorij%20i%20servis.md) (12.8-12.13) |

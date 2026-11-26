# OOPJ - Vježbe

_Univerzitet u Zenici - Politehnički fakultet_

Materijali za vježbe iz predmeta **Objektno-orijentisani programski jezici (OOPJ)**. Vježbe prate udžbenik iz [literature](#literatura). Ovaj repozitorij obuhvata **vježbe 9-15** (druga polovina semestra); prvih osam vježbi vodio je asistent Tabak.

## Nastavnički tim

| Uloga     | Ime                          |
| --------- | ---------------------------- |
| Profesor  | doc. dr. Adnan Dželihodžić   |
| Asistent  | mr. viši as. Edin Tabak      |
| Asistent  | Safet Imamović, s.i.p.       |
| Asistent  | Imad Buljić, s.i.p.          |

## Vježbe

| #   | Vježba                                                                                                  | Poglavlje knjige | Kod                                                                                              |
| --- | ------------------------------------------------------------------------------------------------------- | ---------------- | ------------------------------------------------------------------------------------------------ |
| 09  | [Nullable, dekonstrukcija, atributi, pokazivači](09-Vjezbe/09%20-%20Nullable,%20Atributi,%20Pokazivaci.md) | 8 (str. 321-376) | [NullableDemo](09-Vjezbe/NullableDemo), [Dekonstrukcija](09-Vjezbe/Dekonstrukcija), [Atributi](09-Vjezbe/Atributi), [Pokazivaci](09-Vjezbe/Pokazivaci) |

## Preuzimanje i pokretanje

Klonirajte repozitorij (potreban je [Git](https://git-scm.com/downloads)):

```bash
git clone https://github.com/SafetImamovic/OOPJ-Vjezbe-2026-27.git
cd OOPJ-Vjezbe-2026-27
```

Pokretanje primjera, npr. iz vježbe 09:

```bash
cd 09-Vjezbe/NullableDemo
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

## Literatura

Udžbenik: _[Objektno-orijentisano programiranje u C#](https://drive.google.com/file/d/147NhnQXFdNU0tCiPAq5A9dOqe3ugBGC3/view)_ (Dželihodžić, Hadžajlić, Tabak, 2. izdanje).

| #   | Poglavlje                     | Bilješke za vježbe |
| --- | ----------------------------- | ------------------ |
| 8   | Napredne jezičke mogućnosti   | [09 - Nullable, Atributi, Pokazivači](09-Vjezbe/09%20-%20Nullable,%20Atributi,%20Pokazivaci.md) |

# Vježba 09 — Upozorenje o zalihi

Napravite konzolnu aplikaciju koja upozorava kada zaliha čaja padne ispod 5 komada.

## 1. Napravite događaj

- Klasa `Proizvod` ima svojstvo `Kolicina` koje počinje od 8 i mijenja se kroz metodu `PostaviKolicinu(int novaKolicina)`.
- Klasa `ZalihaEventArgs` nasljeđuje `EventArgs` i ima svojstva samo za čitanje `StaraKolicina` i `NovaKolicina`.
- Deklarirajte `public event EventHandler<ZalihaEventArgs>? ZalihaIspodMinimuma`. U metodi `PostaviKolicinu` prvo ažurirajte količinu, pa objavite događaj ako je stara količina bila 5 ili više, a nova je manja od 5.
- Za objavu koristite metodu `protected virtual void OnZalihaIspodMinimuma(ZalihaEventArgs e)`. U njoj pozovite `ZalihaIspodMinimuma?.Invoke(this, e)`.

## 2. Pretplatite se i provjerite

U `Program.cs` napravite jedan proizvod. Pomoću `+=` pretplatite dva obrađivača.

1. **Imenovana metoda** koristi `sender` da pročita trenutnu količinu proizvoda i ispiše upozorenje.
2. **Lambda** ispisuje `e.NovaKolicina`, npr. `Lambda: nova količina 4`. Sačuvajte lambdu u varijabli tipa `EventHandler<ZalihaEventArgs>` kako biste je mogli odjaviti.

| Promjena količine                               | Šta se očekuje                                                    |
| ----------------------------------------------- | ----------------------------------------------------------------- |
| 8 → 4                                           | Ispis upozorenja i ispis lambde s brojem 4                        |
| 4 → 5 → 3                                       | Ispis upozorenja i ispis lambde s brojem 3, oba pri prelasku na 3 |
| Odjavite lambdu pomoću `-=`, pa postavite 5 → 2 | Pri prelasku na 2 ispisuje se samo upozorenje, lambda šuti        |

**Kratko pitanje** — Ko smije objaviti događaj i zašto pri odjavi koristimo sačuvani delegat?

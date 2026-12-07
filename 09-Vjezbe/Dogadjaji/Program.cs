// Vježba 09 - Događaji (knjiga, odjeljak 7.2)

// 1. Problem: javno polje tipa delegata
Console.WriteLine("== 1. Javno polje-delegat ==");
var racunPolje = new RacunSaPoljem();
racunPolje.PromjenaStanja += s => Console.WriteLine($"  SMS: stanje {s} KM");
racunPolje.PromjenaStanja += s => Console.WriteLine($"  Dnevnik: {s} KM");
racunPolje.Uplati(100m);

racunPolje.PromjenaStanja = s => Console.WriteLine($"  Samo ja: {s} KM"); // '=' briše SMS i dnevnik
racunPolje.Uplati(50m);
racunPolje.PromjenaStanja(1_000_000m);                                     // "lažna" obavijest izvana

// 2. Ključna riječ event: izvana samo += i -=
Console.WriteLine("\n== 2. event ==");
var racunEvent = new RacunSaDogadjajem();
racunEvent.PromjenaStanja += s => Console.WriteLine($"  SMS: stanje {s} KM");
racunEvent.Uplati(100m);
// racunEvent.PromjenaStanja = s => { };   // CS0070
// racunEvent.PromjenaStanja(1_000_000m);  // CS0070

// 3. Standardni .NET obrazac: EventHandler<T>, EventArgs, OnNaziv
Console.WriteLine("\n== 3. Standardni obrazac ==");
var racun = new BankovniRacun("1340-0000-1234", donjaGranica: 100m);
racun.NiskoStanje += PosaljiSms;
racun.NiskoStanje += (_, e) => Console.WriteLine($"  Dnevnik: ispod granice ({e.Stanje:N2})");


racun.Uplati(500m);
racun.Isplati(350m);   // 150 KM: iznad granice
racun.Isplati(80m);    // 70 KM: događaj se okida

return 0;
// 4. Odjava: lambda se može odjaviti samo ako je sačuvana
Console.WriteLine("\n== 4. Odjava ==");
var senzor = new Senzor();
senzor.Mjerenje += (_, t) => Console.WriteLine($"  A: {t} °C");
senzor.Mjerenje -= (_, t) => Console.WriteLine($"  A: {t} °C");   // nova lambda, ne odjavljuje ništa
senzor.Izmjeri(21);

EventHandler<int> b = (_, t) => Console.WriteLine($"  B: {t} °C");
senzor.Mjerenje += b;
senzor.Izmjeri(22);
senzor.Mjerenje -= b;                                               // ista instanca: odjava radi
senzor.Izmjeri(23);

static void PosaljiSms(object? posiljalac, NiskoStanjeEventArgs e)
{
        var r = (BankovniRacun)posiljalac!;
        Console.WriteLine($"  SMS za {r.Broj}: stanje {e.Stanje:N2} KM");
}

class RacunSaPoljem
{
        public Action<decimal>? PromjenaStanja;          // javno polje!
        public decimal Stanje { get; private set; }

        public void Uplati(decimal iznos)
        {
                Stanje += iznos;
                PromjenaStanja?.Invoke(Stanje);
        }
}

class RacunSaDogadjajem
{
        public event Action<decimal>? PromjenaStanja;    // događaj
        public decimal Stanje { get; private set; }

        public void Uplati(decimal iznos)
        {
                Stanje += iznos;
                PromjenaStanja?.Invoke(Stanje);              // unutar klase poziv je dozvoljen
        }
}

class NiskoStanjeEventArgs(decimal stanje) : EventArgs
{
        public decimal Stanje { get; } = stanje;
}

class BankovniRacun(string broj, decimal donjaGranica)
{
        public string Broj { get; } = broj;
        public decimal Stanje { get; private set; }

        public event EventHandler<NiskoStanjeEventArgs>? NiskoStanje;

        public void Uplati(decimal iznos) => Stanje += iznos;

        public void Isplati(decimal iznos)
        {
                Stanje -= iznos;
                Console.WriteLine($"Isplata {iznos:N2}, stanje {Stanje:N2}");
                if (Stanje < donjaGranica)
                {
                        OnNiskoStanje(new NiskoStanjeEventArgs(Stanje));
                }
        }

        protected virtual void OnNiskoStanje(NiskoStanjeEventArgs e) =>
            NiskoStanje?.Invoke(this, e);
}

class Senzor
{
        public event EventHandler<int>? Mjerenje;

        public void Izmjeri(int temperatura)
        {
                Console.WriteLine($"Mjerenje {temperatura} °C");
                Mjerenje?.Invoke(this, temperatura);
        }
}

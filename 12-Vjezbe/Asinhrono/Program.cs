// Vježba 12 - Asinhrono programiranje (knjiga, odjeljci 11.1-11.7, str. 479-502)

using System.Diagnostics;

// 1. Sinhrono, await jedan po jedan, i Task.WhenAll
Naslov("1. Tri zahtjeva po 300 ms");

var sat = Stopwatch.StartNew();
Dohvati("Ocjene", 300);
Dohvati("Predmeti", 300);
Dohvati("Studenti", 300);
Console.WriteLine($"Sinhrono (Thread.Sleep):      ~{Ms(sat)} ms");

sat.Restart();
await DohvatiAsync("Ocjene", 300);
await DohvatiAsync("Predmeti", 300);
await DohvatiAsync("Studenti", 300);
Console.WriteLine($"await jedan za drugim:        ~{Ms(sat)} ms");

sat.Restart();
Task<string> t1 = DohvatiAsync("Ocjene", 300);    // zadatak kreće odmah pri pozivu
Task<string> t2 = DohvatiAsync("Predmeti", 300);
Task<string> t3 = DohvatiAsync("Studenti", 300);
string[] rezultati = await Task.WhenAll(t1, t2, t3);
Console.WriteLine($"Pokreni sve, pa Task.WhenAll: ~{Ms(sat)} ms");
Console.WriteLine(string.Join(" | ", rezultati));

// 2. Redoslijed: async metoda radi sinhrono do prvog await, pa vraća kontrolu
Naslov("2. Šta se dešava na await");

Console.WriteLine("A: prije poziva");
Task posao = PrikaziRedoslijed();
Console.WriteLine("C: poziv se vratio, a metoda još čeka");
await posao;
Console.WriteLine("E: posao završen");

// 3. CPU-bound posao: Task.Run ga šalje na nit iz skupa niti
Naslov("3. Task.Run za CPU-bound posao");

Task<int> brojanje = Task.Run(() => BrojProstih(3_000_000));
Console.WriteLine($"Glavna nit je slobodna dok se računa (IsCompleted = {brojanje.IsCompleted})");
int prostih = await brojanje;
Console.WriteLine($"Prostih brojeva do 3 000 000: {prostih} (IsCompleted = {brojanje.IsCompleted})");

// 4. Kompozicija: WhenAny i WaitAsync
Naslov("4. WhenAny i WaitAsync");

Task<string>[] serveri =
[
    DohvatiAsync("Server A", 300),
    DohvatiAsync("Server B", 100),
    DohvatiAsync("Server C", 500),
];
Task<string> prvi = await Task.WhenAny(serveri);
Console.WriteLine($"Najbrži: {await prvi}; završenih: {serveri.Count(s => s.IsCompleted)} od {serveri.Length}");
await Task.WhenAll(serveri);   // ne ostavljamo zadatke "bez nadzora"

try
{
    string odgovor = await DohvatiAsync("Spori servis", 2000).WaitAsync(TimeSpan.FromMilliseconds(200));
    Console.WriteLine(odgovor);
}
catch (TimeoutException)
{
    Console.WriteLine("Spori servis nije odgovorio za 200 ms");
}

// 5. Otkazivanje: CancellationTokenSource daje signal, metoda ga provjerava
Naslov("5. Otkazivanje");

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

// 6. Izuzeci: izuzetak se čuva u zadatku i baca se na await
Naslov("6. Izuzeci u asinhronom kodu");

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

Task svi = Task.WhenAll(
    BaciNakon("Greška u servisu A", 100),
    BaciNakon("Greška u servisu B", 150),
    DohvatiAsync("Servis C", 50));
try
{
    await svi;
}
catch (Exception ex)
{
    Console.WriteLine($"await baca samo prvi: {ex.Message}");
    Console.WriteLine($"Svi izuzeci: {string.Join(", ", svi.Exception!.InnerExceptions.Select(e => e.Message))}");
}

static string Dohvati(string naziv, int ms)
{
    Thread.Sleep(ms);       // blokira nit
    return $"{naziv} OK";
}

static async Task<string> DohvatiAsync(string naziv, int ms)
{
    await Task.Delay(ms);   // čeka bez blokiranja niti (simulacija diska ili mreže)
    return $"{naziv} OK";
}

static async Task PrikaziRedoslijed()
{
    Console.WriteLine("B: u metodi, prije await");
    await Task.Delay(100);
    Console.WriteLine("D: nastavak poslije await");
}

static int BrojProstih(int granica)
{
    int broj = 0;
    for (int n = 2; n <= granica; n++)
    {
        bool prost = true;
        for (int d = 2; d * d <= n; d++)
        {
            if (n % d == 0)
            {
                prost = false;
                break;
            }
        }
        if (prost) broj++;
    }
    return broj;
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

static async Task BaciNakon(string poruka, int ms)
{
    await Task.Delay(ms);
    throw new InvalidOperationException(poruka);
}

static long Ms(Stopwatch sat) => (long)Math.Round(sat.ElapsedMilliseconds / 100.0) * 100;

static void Naslov(string tekst) => Console.WriteLine($"\n=== {tekst} ===");

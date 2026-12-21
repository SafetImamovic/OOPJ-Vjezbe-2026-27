// Vježba 12 - Zadatak: otkazivanje preuzimanja (knjiga, zadatak 11.2) i LINQ izvještaj

using var cts = new CancellationTokenSource();
cts.CancelAfter(TimeSpan.FromMilliseconds(250));

int[] trajanja = [100, 200, 300, 400, 500];
int pokrenuto = 0;

var preuzimanja = trajanja
    .Select(ms =>
    {
        pokrenuto++;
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

Console.WriteLine();
Console.WriteLine($"Uspješno ({uspjesna.Count}): {string.Join(", ", uspjesna.Select(u => $"{u.Naziv} {u.Kb} KB"))}");
Console.WriteLine($"Otkazano: {string.Join(", ", otkazana)}");
Console.WriteLine($"Ukupno preuzeto: {uspjesna.Sum(u => u.Kb)} KB");
Console.WriteLine($"Pokrenuto preuzimanja: {pokrenuto}");

/// <summary>Simulira preuzimanje fajla koje traje <paramref name="ms"/> milisekundi.</summary>
/// <returns>Veličina preuzetog fajla u KB.</returns>
/// <exception cref="OperationCanceledException">Otkazivanje je zatraženo prije kraja preuzimanja.</exception>
static async Task<int> PreuzmiAsync(string naziv, int ms, CancellationToken token)
{
    await Task.Delay(ms, token);
    Console.WriteLine($"Preuzeto: {naziv}");
    return ms * 12;
}

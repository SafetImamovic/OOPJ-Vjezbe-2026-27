// Vježba 11 - Zadatak: statistika u jednoj n-torki (knjiga, zadatak 8.6)

int[] bodovi = [45, 87, 63, 99, 51, 72];

var stat = Statistika(bodovi);
var (min, max, prosjek, polozenih) = stat;
Console.WriteLine($"Min: {min}, max: {max}, prosjek: {prosjek:F2}, položenih: {polozenih}");

var ista = Statistika([72, 51, 99, 63, 87, 45]);   // isti bodovi, drugi redoslijed
Console.WriteLine($"Iste vrijednosti: {stat == ista}");

/// <summary>Vraća minimum, maksimum, prosjek i broj položenih ispita (55 ili više bodova).</summary>
/// <exception cref="ArgumentException">Niz je prazan.</exception>
static (int Min, int Max, double Prosjek, int Polozenih) Statistika(int[] bodovi)
{
    if (bodovi.Length == 0)
        throw new ArgumentException("Niz ne smije biti prazan.", nameof(bodovi));

    int min = int.MaxValue, max = int.MinValue, zbir = 0, polozenih = 0;
    foreach (int b in bodovi)
    {
        if (b < min) min = b;
        if (b > max) max = b;
        zbir += b;
        if (b >= 55) polozenih++;
    }
    return (min, max, (double)zbir / bodovi.Length, polozenih);
}

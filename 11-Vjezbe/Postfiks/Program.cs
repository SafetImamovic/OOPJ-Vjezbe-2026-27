// Vježba 11 - Samostalni rad: postfiksni kalkulator (knjiga, zadatak 10.5)

using System.Globalization;

string[] izrazi = ["5 1 2 + 4 * + 3 -", "2 3 4 * +", "10 2 /", "1 +", "3 4 %"];

foreach (string izraz in izrazi)
{
    try
    {
        Console.WriteLine($"{izraz,-20} = {Izracunaj(izraz)}");
    }
    catch (ArgumentException e)
    {
        Console.WriteLine($"{izraz,-20} : {e.Message}");
    }
}

/// <summary>Računa izraz u postfiksnom zapisu, npr. <c>"5 1 2 + 4 * + 3 -"</c>.</summary>
/// <exception cref="ArgumentException">Izraz sadrži nepoznat znak, operator bez dva operanda ili je nepotpun.</exception>
static double Izracunaj(string izraz)
{
    Stack<double> stek = new();

    foreach (string dio in izraz.Split(' ', StringSplitOptions.RemoveEmptyEntries))
    {
        if (double.TryParse(dio, NumberStyles.Float, CultureInfo.InvariantCulture, out double broj))
        {
            stek.Push(broj);
            continue;
        }

        if (!stek.TryPop(out double b) || !stek.TryPop(out double a))
            throw new ArgumentException($"Operator '{dio}' nema dva operanda.");

        stek.Push(dio switch
        {
            "+" => a + b,
            "-" => a - b,
            "*" => a * b,
            "/" => a / b,
            _ => throw new ArgumentException($"Nepoznat znak '{dio}'."),
        });
    }

    return stek is { Count: 1 }
        ? stek.Pop()
        : throw new ArgumentException("Izraz nije potpun.");
}

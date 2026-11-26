// Vježba 09 - Zadatak: narudžba koja objavljuje promjenu statusa

var narudzba = new Narudzba(17, "Ajna");

narudzba.StatusPromijenjen += Obavijesti.Email;
narudzba.StatusPromijenjen += Obavijesti.Sms;

var dnevnik = new List<string>();
narudzba.StatusPromijenjen += (_, e) => dnevnik.Add($"{e.Stari} -> {e.Novi}");   // closure nad listom

narudzba.PromijeniStatus(Status.Placena);
narudzba.PromijeniStatus(Status.Placena);      // isti status: nema događaja

narudzba.StatusPromijenjen -= Obavijesti.Sms;  // kupac isključio SMS
narudzba.PromijeniStatus(Status.Poslana);
narudzba.PromijeniStatus(Status.Isporucena);

Console.WriteLine($"Dnevnik: {string.Join(", ", dnevnik)}");

enum Status { Kreirana, Placena, Poslana, Isporucena }

class StatusEventArgs(Status stari, Status novi) : EventArgs
{
    public Status Stari { get; } = stari;
    public Status Novi { get; } = novi;
}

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

static class Obavijesti
{
    public static void Email(object? posiljalac, StatusEventArgs e)
    {
        var n = (Narudzba)posiljalac!;
        Console.WriteLine($"E-mail za {n.Kupac}: narudžba #{n.Id} je {e.Novi}");
    }

    public static void Sms(object? posiljalac, StatusEventArgs e)
    {
        var n = (Narudzba)posiljalac!;
        Console.WriteLine($"SMS za {n.Kupac}: #{n.Id} {e.Stari} -> {e.Novi}");
    }
}

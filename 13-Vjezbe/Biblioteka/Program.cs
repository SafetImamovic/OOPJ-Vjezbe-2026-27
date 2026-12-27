using Biblioteka.Data;
using Biblioteka.Models;
using Biblioteka.Repositories;
using Biblioteka.Services;

using var db = new AppDbContext();

PocetniPodaci.Dodaj(db);

IAppService servis = new AppService(new KnjigaRepository(db), new Repository<Autor>(db));

KnjigaFormatter puniFormat = k => $"{k.Naslov} ({k.Godina}) - {k.Autor.Ime}";
KnjigaFormatter kratkiFormat = k => k.Naslov;

void Ispisi(KnjigaFormatter format)
{
    foreach (Knjiga k in servis.Sve())
        Console.WriteLine(format(k));
}

Ispisi(puniFormat);
Ispisi(kratkiFormat);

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

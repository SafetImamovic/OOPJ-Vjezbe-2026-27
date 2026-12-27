using Biblioteka.Data;
using Biblioteka.Models;
using Biblioteka.Repositories;
using Biblioteka.Services;

using var db = new AppDbContext();

PocetniPodaci.Dodaj(db);

var knjige = new KnjigaRepository(db);
var servis = new PosudbaService(new PosudbaRepository(db), knjige);

int cuprija = knjige.GetAll().First(k => k.Naslov == "Na Drini ćuprija").Id;

servis.Posudi(cuprija, "Amina");
Ispisi();
Probaj(() => servis.Posudi(cuprija, "Emir"));

servis.Vrati(cuprija);
servis.Posudi(cuprija, "Emir");
Ispisi();
servis.Vrati(cuprija);

Probaj(() => servis.Vrati(cuprija));
Probaj(() => servis.Posudi(999, "Lejla"));
Probaj(() => servis.Posudi(cuprija, ""));

void Ispisi()
{
    foreach (Posudba p in servis.Aktivne())
    {
        Console.WriteLine($"Posuđeno: {p.Knjiga.Naslov} -> {p.Clan}");
    }
}

void Probaj(Action akcija)
{
    try
    {
        akcija();
    }
    catch (Exception ex)
    {
        Console.WriteLine($"{ex.GetType().Name}: {ex.Message}");
    }
}

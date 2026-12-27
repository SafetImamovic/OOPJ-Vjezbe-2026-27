using Biblioteka.Models;
using Biblioteka.Repositories;

namespace Biblioteka.Services;

class AppService(IRepository<Knjiga> knjige, IRepository<Autor> autori) : IAppService
{
    private readonly Dictionary<int, Autor> autoriPoId = autori.GetAll().ToDictionary(a => a.Id);

    public List<Knjiga> Sve() => knjige.GetAll();

    public Dictionary<string, int> BrojPoAutoru() =>
        knjige.GetAll().CountBy(k => k.Autor.Ime).ToDictionary();

    public Knjiga Dodaj(string naslov, int godina, int autorId)
    {
        if (string.IsNullOrWhiteSpace(naslov))
            throw new ArgumentException("Naslov je obavezan.", nameof(naslov));
        if (godina < 1 || godina > DateTime.Today.Year)
            throw new ArgumentOutOfRangeException(nameof(godina), "Godina nije ispravna.");
        if (!autoriPoId.TryGetValue(autorId, out Autor? autor))
            throw new KeyNotFoundException($"Autor {autorId} ne postoji.");

        var knjiga = new Knjiga { Naslov = naslov, Godina = godina, Autor = autor };
        knjige.Add(knjiga);
        return knjiga;
    }

    public void Obrisi(int id)
    {
        Knjiga knjiga = knjige.GetById(id)
            ?? throw new KeyNotFoundException($"Knjiga {id} ne postoji.");
        knjige.Delete(knjiga);
    }

    public Autor DodajAutora(string ime)
    {
        if (string.IsNullOrWhiteSpace(ime))
            throw new ArgumentException("Ime je obavezno.", nameof(ime));

        var autor = new Autor { Ime = ime };
        autori.Add(autor);
        autoriPoId.Add(autor.Id, autor);
        return autor;
    }

    public void ObrisiAutora(int id)
    {
        if (!autoriPoId.TryGetValue(id, out Autor? autor))
            throw new KeyNotFoundException($"Autor {id} ne postoji.");

        autori.Delete(autor);
        autoriPoId.Remove(id);
    }
}

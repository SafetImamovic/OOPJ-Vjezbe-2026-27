using Biblioteka.Models;
using Biblioteka.Repositories;

namespace Biblioteka.Services;

class PosudbaService(IRepository<Posudba> posudbe, IRepository<Knjiga> knjige)
{
    public List<Posudba> Aktivne() => posudbe.GetAll().Where(p => p.DatumVracanja is null).ToList();

    /// <exception cref="ArgumentException">Ime člana je prazno.</exception>
    /// <exception cref="KeyNotFoundException">Knjiga ne postoji.</exception>
    /// <exception cref="InvalidOperationException">Knjiga je već posuđena.</exception>
    public void Posudi(int knjigaId, string clan)
    {
        if (string.IsNullOrWhiteSpace(clan))
            throw new ArgumentException("Ime člana je obavezno.", nameof(clan));

        Knjiga knjiga = knjige.GetById(knjigaId)
            ?? throw new KeyNotFoundException($"Knjiga {knjigaId} ne postoji.");

        if (AktivnaZa(knjigaId) is { } aktivna)
            throw new InvalidOperationException($"Knjiga \"{knjiga.Naslov}\" je već posuđena ({aktivna.Clan}).");

        posudbe.Add(new Posudba
        {
            KnjigaId = knjigaId,
            Clan = clan.Trim(),
            DatumPosudbe = DateOnly.FromDateTime(DateTime.Today),
        });
    }

    /// <exception cref="InvalidOperationException">Knjiga nije posuđena.</exception>
    public void Vrati(int knjigaId)
    {
        Posudba posudba = AktivnaZa(knjigaId)
            ?? throw new InvalidOperationException($"Knjiga {knjigaId} nije posuđena.");

        posudba.DatumVracanja = DateOnly.FromDateTime(DateTime.Today);
        posudbe.Update(posudba);
    }

    Posudba? AktivnaZa(int knjigaId) => Aktivne().FirstOrDefault(p => p.KnjigaId == knjigaId);
}

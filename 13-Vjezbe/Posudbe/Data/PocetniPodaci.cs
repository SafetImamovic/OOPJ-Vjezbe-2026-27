using Biblioteka.Models;

namespace Biblioteka.Data;

static class PocetniPodaci
{
    public static void Dodaj(AppDbContext db)
    {
        if (db.Autori.Any())
            return;

        var andric = new Autor { Ime = "Ivo Andrić" };
        andric.Knjige.Add(new Knjiga { Naslov = "Na Drini ćuprija", Godina = 1945 });
        andric.Knjige.Add(new Knjiga { Naslov = "Prokleta avlija", Godina = 1954 });

        var selimovic = new Autor { Ime = "Meša Selimović" };
        selimovic.Knjige.Add(new Knjiga { Naslov = "Derviš i smrt", Godina = 1966 });

        db.Autori.AddRange(andric, selimovic);
        db.SaveChanges();
    }
}

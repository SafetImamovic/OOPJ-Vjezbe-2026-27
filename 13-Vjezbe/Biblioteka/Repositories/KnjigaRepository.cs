using Biblioteka.Data;
using Biblioteka.Models;
using Microsoft.EntityFrameworkCore;

namespace Biblioteka.Repositories;

class KnjigaRepository(AppDbContext db) : Repository<Knjiga>(db)
{
    public override List<Knjiga> GetAll() =>
        Db.Knjige.Include(k => k.Autor).OrderBy(k => k.Naslov).ToList();

    public override Knjiga? GetById(int id) =>
        Db.Knjige.Include(k => k.Autor).FirstOrDefault(k => k.Id == id);
}

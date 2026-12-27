using Biblioteka.Data;
using Biblioteka.Models;
using Microsoft.EntityFrameworkCore;

namespace Biblioteka.Repositories;

class PosudbaRepository(AppDbContext db) : Repository<Posudba>(db)
{
    public override List<Posudba> GetAll() =>
        Db.Posudbe.Include(p => p.Knjiga).ToList();

    public override Posudba? GetById(int id) =>
        Db.Posudbe.Include(p => p.Knjiga).FirstOrDefault(p => p.Id == id);
}

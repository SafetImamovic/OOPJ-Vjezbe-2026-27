using Biblioteka.Data;

namespace Biblioteka.Repositories;

class Repository<T>(AppDbContext db) : IRepository<T> where T : class
{
    protected AppDbContext Db { get; } = db;

    public virtual List<T> GetAll() => Db.Set<T>().ToList();

    public virtual T? GetById(int id) => Db.Set<T>().Find(id);

    public void Add(T entitet)
    {
        Db.Set<T>().Add(entitet);
        Db.SaveChanges();
    }

    public void Update(T entitet)
    {
        Db.Set<T>().Update(entitet);
        Db.SaveChanges();
    }

    public void Delete(T entitet)
    {
        Db.Set<T>().Remove(entitet);
        Db.SaveChanges();
    }
}

namespace Biblioteka.Repositories;

interface IRepository<T> where T : class
{
    List<T> GetAll();
    T? GetById(int id);
    void Add(T entitet);
    void Update(T entitet);
    void Delete(T entitet);
}

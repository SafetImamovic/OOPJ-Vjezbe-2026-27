using Biblioteka.Models;
using Microsoft.EntityFrameworkCore;

namespace Biblioteka.Data;

class AppDbContext : DbContext
{
    public DbSet<Knjiga> Knjige => Set<Knjiga>();
    public DbSet<Autor> Autori => Set<Autor>();
    public DbSet<Posudba> Posudbe => Set<Posudba>();

    protected override void OnConfiguring(DbContextOptionsBuilder opcije)
    {
        opcije.UseSqlite("Data Source=posudbe.db");
    }
}

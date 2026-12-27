namespace Biblioteka.Models;

class Knjiga : Publikacija
{
    public int Godina { get; set; }
    public int AutorId { get; set; }
    public Autor Autor { get; set; } = null!;
}

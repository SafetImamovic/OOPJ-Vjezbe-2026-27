namespace Biblioteka.Models;

class Autor
{
    public int Id { get; set; }
    public string Ime { get; set; } = "";
    public List<Knjiga> Knjige { get; set; } = [];
}

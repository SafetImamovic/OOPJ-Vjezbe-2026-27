namespace Biblioteka.Models;

class Posudba
{
    public int Id { get; set; }
    public string Clan { get; set; } = "";
    public DateOnly DatumPosudbe { get; set; }
    public DateOnly? DatumVracanja { get; set; }           // null: knjiga još nije vraćena
    public int KnjigaId { get; set; }
    public Knjiga Knjiga { get; set; } = null!;
}

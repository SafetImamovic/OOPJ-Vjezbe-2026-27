namespace NullableDemo;

public class Knjiga
{
    public required string Naziv { get; init; }
    public int? BrojKopija { get; init; }
    public DateTime? DatumPublikacije { get; init; }
}

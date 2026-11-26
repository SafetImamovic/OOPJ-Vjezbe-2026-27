// 1. Tuple se dekonstruise bez ikakve pripreme
var (ime, godine) = ("Ana", 20);
Console.WriteLine($"{ime}, {godine}");

// 2. Vlastita klasa treba metodu Deconstruct
var t1 = new Tacka(5, 2);
var (ox, oy) = t1;
Console.WriteLine($"({ox}, {oy})");

// 3. Discard: ne treba nam sve
var (_, samoY) = t1;
Console.WriteLine($"Y = {samoY}");

// 4. Pozicioni pattern radi preko Deconstruct
if (t1 is (5, var y))
    Console.WriteLine($"X je 5, Y je {y}");

string opis = t1 switch
{
    (0, 0) => "ishodiste",
    (var x, 0) => $"na X osi, x = {x}",
    (0, var yy) => $"na Y osi, y = {yy}",
    _ => "negdje u ravni"
};
Console.WriteLine(opis);

// 5. Zadatak: Student
var student = new Student("Amra", "Hodzic", "IB230001");
var (i, p, _) = student;
Console.WriteLine($"{i} {p}");

class Tacka(int x, int y)
{
    public int X { get; } = x;
    public int Y { get; } = y;

    public void Deconstruct(out int x, out int y) => (x, y) = (X, Y);
}

class Student(string ime, string prezime, string indeks)
{
    public string Ime { get; } = ime;
    public string Prezime { get; } = prezime;
    public string Indeks { get; } = indeks;

    public void Deconstruct(out string ime, out string prezime, out string indeks)
        => (ime, prezime, indeks) = (Ime, Prezime, Indeks);
}

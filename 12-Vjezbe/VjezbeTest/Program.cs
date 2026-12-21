Student[] studenti =
[
    new("Ajna", "Zenica", 87),
    new("Tarik", "Kakanj", 48),
    new("Emina", "Zenica", 92),
    new("Lejla", "Travnik", 96),
    new("Emir", "Kakanj", 71),
    new("Hana", "Travnik", 55),
    new("Amar", "Zenica", 63),
];


var upitQuery =
from s in studenti
where s.Bodovi >= 55
orderby s.Bodovi descending
select s.Ime;

Console.WriteLine(upitQuery.R);


record Student(string Ime, string Grad, int Bodovi);



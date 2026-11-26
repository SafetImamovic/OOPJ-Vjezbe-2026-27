namespace NullableDemo;

public class Knjizara
{
        public void PrikaziInfoKnjige(Knjiga k)
        {
                string kopije = k.BrojKopija?.ToString() ?? "N/A";
                string datum = k.DatumPublikacije?.ToString("dd.MM.yyyy") ?? "Nema dostupnog datuma";

                Console.WriteLine($"""
            Naslov: {k.Naziv}
            Broj kopija: {kopije}
            Datum publikacije: {datum}
            """);
        }
}

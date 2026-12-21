using System.Diagnostics;

namespace VjezbeTest2;

internal class Program
{
        public static async Task Main()
        {
                var vjezbe = new Vjezbe();
                await vjezbe.Main();
        }
}

public class Vjezbe
{
        public Student[] studenti =
        [
                new("Ajna", "Zenica", 87),
                new("Tarik", "Kakanj", 48),
                new("Emina", "Zenica", 92),
                new("Lejla", "Travnik", 96),
                new("Emir", "Kakanj", 71),
                new("Hana", "Travnik", 55),
                new("Amar", "Zenica", 63),
        ];

        public async Task Main()
        {
                Console.WriteLine("Main!");
                //Z1();
                //Z2();
                //Z4();
                await Z5();
        }

        static void Z4()
        {
                long start = Stopwatch.GetTimestamp();

                long suma = 0;
                for (int i = 0; i < 100_000_000; i++)
                {
                        suma += i;
                }

                long end = Stopwatch.GetTimestamp();

                long elapsed = end - start;

                Console.WriteLine($"Suma: {suma}");
                Console.WriteLine($"Elapsed Time: {elapsed:F0}ms");
        }

        static async Task Z5()
        {

                long start = Stopwatch.GetTimestamp();

                /*
                Task a = Task.Delay(500);

                Task b = Task.Delay(300);

                await a;

                await b;
                */

                await Task.Delay(500);
                await Task.Delay(300);

                long end = Stopwatch.GetTimestamp();

                double elapsed = (end - start) * 1000.0 / Stopwatch.Frequency;

                Console.WriteLine($"Elapsed Time: {elapsed:F0}ms");

        }

        void Z1()
        {
                var upit =
                        from s in studenti
                        where s.Bodovi <= 55
                        orderby s.Bodovi descending
                        select new { s.Ime, s.Bodovi };

                foreach (var s in upit)
                {
                        Console.WriteLine(s);
                }
        }

        void Z2()
        {
                var upit =
                        studenti.Where(s => s.Bodovi >= 55)
                        .OrderByDescending(s => s.Bodovi)
                        .Select(s => (s.Ime, s.Bodovi));

                foreach (var s in upit)
                {
                        Console.WriteLine(s);
                }
        }

        static void Z3()
        {
                List<int> brojevi = [1, 2, 3, 4, 5];

                IEnumerable<int>? veciOdDva = brojevi.Where(b =>
                {
                        Console.Write($"[provjeravam {b}] ");
                        return b > 2;
                });

                Console.WriteLine("Upit je definisan, ali nijedan element još nije provjeren.");

                brojevi.Add(6);   // izmjena izvora PRIJE obilaska: upit će vidjeti i 6


                foreach (int b in veciOdDva)
                {
                        Console.WriteLine($"-> {b}");
                }

                Console.WriteLine($"Count() ponovo obilazi izvor: {veciOdDva.Count()}");
        }
}

public record Student(string Ime, string Grad, int Bodovi);

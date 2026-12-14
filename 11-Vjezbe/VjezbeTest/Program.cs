namespace VjezbeTest;

class Program
{
        static void Main()
        {
                Console.WriteLine("Sedmica 11!");

                Z1();
                Z2();
                Z3();
                Z4();
                Z5();
                Z6();
                Z7();
        }

        static void Z1()
        {
                int a = 29;
                int b = 7;

                var rezultat = Podijeli(a, b);
                PodijeliIspis(a, b, rezultat);

        }

        static void Z7()
        {
                int[] test_a = [2, 7, 11, 15];
                int[] test_b = [3, 2, 4];
                int[] test_c = [3, 3];
                int[] test_d = [1, 2, 3];

                (int[], int)[] tests = [(test_a, 9), (test_b, 6), (test_c, 6), (test_d, 7)];

                foreach (var test in tests)
                {
                        var rez = TwoSum1(test.Item1, test.Item2);

                        Console.WriteLine($"Target: {test.Item2}, Result: " + (rez?.ToString() ?? "null"));
                }

                foreach (var test in tests)
                {
                        var rez = TwoSum(test.Item1, test.Item2);

                        Console.WriteLine($"Target: {test.Item2}, Result: " + (rez?.ToString() ?? "null"));
                }
        }

        static (int I, int J)? TwoSum1(int[] brojevi, int target)
        {
                for (int i = 0; i < brojevi.Length; i++)
                {
                        for (int j = 0; j < brojevi.Length; j++)
                        {
                                if (i == j)
                                {
                                        continue;
                                }

                                if (brojevi[i] + brojevi[j] == target)
                                {
                                        return (j, i);
                                }
                        }
                }

                return null;
        }

        static (int I, int J)? TwoSum(int[] brojevi, int target)
        {
                Dictionary<int, int> dict = [];

                for (int i = 0; i < brojevi.Length; i++)
                {
                        int b = target - brojevi[i];

                        if (dict.TryGetValue(b, out int j))
                        {
                                return (i, j);
                        }

                        dict.TryAdd(brojevi[i], i);
                }

                return null;
        }

        static void Z2()
        {
                var t = (Ime: "Ajna", Godina: 2);
                Console.WriteLine(t);
                Console.WriteLine(t == ("Ajna", 2));
                Console.WriteLine(t.Item2);
        }

        static void Z3()
        {
                int[] bodovi = [45, 87, 63, 99, 51, 72];

                var r = Statistika(bodovi, out bool success);

                Console.Write("Unos: ");

                for (int i = 0; i < bodovi.Length; i++)
                {
                        Console.Write(bodovi[i] + (i != bodovi.Length - 1 ? ", " : ".\n"));
                }

                if (success)
                {
                        Console.WriteLine($"Min: {r.Min}, Max: {r.Max}, Prosjek: {r.Prosjek}, Polozenih: {r.Polozenih}");
                }
        }

        static void Z4()
        {
                Console.WriteLine(new Dosije("Ajna", [8, 9]) == new Dosije("Ajna", [8, 9]));
                var d1 = new Dosije("Ajna", [8, 9]);
                Console.WriteLine(d1 == d1 with { });
        }

        static void Z5()
        {
                int[] test = [-5, 10, 20, 30, 100, -56, 67];

                foreach (int t in test)
                {
                        string result = Vrijeme(t);

                        Console.WriteLine(t + ": " + result);
                }
        }


        static void Z6()
        {
                int[] niz = [2, 4];

                string rez = Opisi(niz);

                Console.WriteLine(rez);
        }

        static string Opisi(int[] niz)
        {
                return niz switch
                {
                        [] => "prazan",
                        [var x] => $"samo {x}",
                        [0, ..] => "pocinje nulom",
                        [var prvi, .., var zadnji] => $"{prvi}...{zadnji}"
                };
        }

        static string Vrijeme(int stepeni)
        {
                return stepeni switch
                {
                        >= 25 => "Vruce",
                        >= 15 => "Ugodno",
                        >= 0 => "Hladno",
                        < 0 => "Led",
                };
        }

        static (int Min, int Max, double Prosjek, int Polozenih) Statistika(int[] bodovi, out bool success)
        {
                if (bodovi.Length == 0)
                {
                        success = false;
                        return (0, 0, 0.0f, 0);
                }

                const int MaxBodovi = 100;
                const int MinBodovi = 55;

                int min = int.MaxValue;
                int max = int.MinValue;
                double suma = 0;
                int polozenih = 0;

                foreach (int bod in bodovi)
                {
                        if (bod > MaxBodovi)
                        {
                                continue;
                        }

                        if (bod < 0)
                        {
                                continue;
                        }

                        if (bod < min)
                        {
                                min = bod;
                        }

                        if (bod > max)
                        {
                                max = bod;
                        }

                        suma += bod;

                        if (bod < MinBodovi)
                        {
                                continue;
                        }

                        polozenih++;
                }

                double prosjek = suma / bodovi.Length;

                success = true;
                return (min, max, prosjek, polozenih);
        }

        static (int Kolicnik, int Ostatak) Podijeli(int a, int b)
        {
                // 17 / 5 = 3
                int kolicnik = a / b;

                // 17 % 5 = 2
                int ostatak = a % b;

                return (kolicnik, ostatak);
        }

        static void PodijeliIspis(int a, int b, (int Kolicnik, int Ostatak) rezultat)
        {
                Console.WriteLine($"{a} = {b} * {rezultat.Kolicnik}" + (rezultat.Ostatak == 0 ? "" : " + " + rezultat.Ostatak));
        }
}

public record Dosije(string Ime, List<int> Ocjene);

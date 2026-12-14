using System.Runtime.Serialization;

namespace Vjezbe;

class Program
{
        static void Main(string[] args)
        {
                Console.WriteLine("Hello, World!");

                string moj = "String";
                moj.MojaFunkcija();

                MojException me = new("string");
                me.MojaFunk();


        }

        static void _2()
        {
                try
                {
                        Obrada();
                }
                catch (Exception ex)
                {
                        Console.WriteLine(ex.StackTrace);
                }
        }

        static void Obrada()
        {
                try
                {
                        Nivo2();
                }
                catch (InvalidOperationException ex)
                {
                        Console.WriteLine("Izuzetak zabilježen!");
                        throw;
                }
        }

        static void Nivo2()
        {
                throw new InvalidOperationException();
        }

        static void _1()
        {
                string? unos = "abc";

                try
                {
                        throw new MojException("moj data");
                }
                catch (MojException ex)
                {
                        Console.WriteLine("moj exception je bacen!");
                        Console.WriteLine(ex.GetType().Name);
                        Console.WriteLine(ex.MojData);
                        return;
                }
                catch (Exception ex)
                {
                        Console.WriteLine("exception je bacen!");
                        Console.WriteLine(ex.GetType().Name);
                        return;
                }
                finally
                {
                        Console.WriteLine("finally");
                }



                // Console.WriteLine($"Broj: {broj}");
        }
}

public class MojException : Exception
{
        public string MojData { get; }

        public MojException(string mojData)
        {
                MojData = mojData;
        }
}

static class Prosirenja
{
        public static void MojaFunkcija(this string s)
        {
                Console.WriteLine("Moja funkcija!");
        }

        public static void MojaFunk(this MojException s)
        {
                Console.WriteLine("Moja funkcija ex!");
        }
}

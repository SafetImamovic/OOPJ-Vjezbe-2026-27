var caj = new Proizvod();

EventHandler<ZalihaEventArgs> ispisiNovuKolicinu = (_, e) => Console.WriteLine($"Lambda: nova količina {e.NovaKolicina}");
caj.ZalihaIspodMinimuma += IspisiUpozorenje;
caj.ZalihaIspodMinimuma += ispisiNovuKolicinu;

caj.PostaviKolicinu(4);
caj.PostaviKolicinu(5);
caj.PostaviKolicinu(3);

caj.ZalihaIspodMinimuma -= ispisiNovuKolicinu;
caj.PostaviKolicinu(5);
caj.PostaviKolicinu(2);

caj.PostaviKolicinu(8);
caj.PostaviKolicinu(2);
static void IspisiUpozorenje(object? sender, ZalihaEventArgs e)
{
        if (sender is Proizvod proizvod)
        {
                Console.WriteLine($"Upozorenje: zaliha čaja pala je sa {e.StaraKolicina} na {proizvod.Kolicina}.");
        }
}

class ZalihaEventArgs(int staraKolicina, int novaKolicina) : EventArgs
{
        public int StaraKolicina { get; } = staraKolicina;

        public int NovaKolicina { get; } = novaKolicina;
}

class Proizvod
{
        private const int MinimalnaKolicina = 5;

        public int Kolicina { get; private set; } = 8;

        public event EventHandler<ZalihaEventArgs>? ZalihaIspodMinimuma;

        public void PostaviKolicinu(int novaKolicina)
        {
                int staraKolicina = Kolicina;

                Kolicina = novaKolicina;

                if (staraKolicina >= MinimalnaKolicina && novaKolicina < MinimalnaKolicina)
                {
                        OnZalihaIspodMinimuma(new ZalihaEventArgs(staraKolicina, novaKolicina));
                }
        }

        protected virtual void OnZalihaIspodMinimuma(ZalihaEventArgs e)
        {
                ZalihaIspodMinimuma?.Invoke(this, e);
        }
}

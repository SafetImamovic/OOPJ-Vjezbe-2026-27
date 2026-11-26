unsafe
{
    // 1. Adresa i dereferenciranje
    int broj = 42;
    int* p = &broj;
    Console.WriteLine($"Vrijednost preko pokazivaca: {*p}");
    *p = 100;
    Console.WriteLine($"broj nakon *p = 100: {broj}");

    // 2. Niz i fixed: GC ne smije pomjeriti niz dok radimo sa adresom
    int[] brojevi = { 10, 20, 30, 40 };
    Console.WriteLine($"Prije:   {brojevi[0]}, {brojevi[1]}");

    fixed (int* a = &brojevi[0], b = &brojevi[1])
    {
        Zamijeni(a, b);
    }

    Console.WriteLine($"Poslije: {brojevi[0]}, {brojevi[1]}");
}

static unsafe void Zamijeni(int* a, int* b)
{
    int temp = *a;
    *a = *b;
    *b = temp;
}

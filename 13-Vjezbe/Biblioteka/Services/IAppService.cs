using Biblioteka.Models;

namespace Biblioteka.Services;

interface IAppService
{
    List<Knjiga> Sve();
    Dictionary<string, int> BrojPoAutoru();
    Knjiga Dodaj(string naslov, int godina, int autorId);
    void Obrisi(int id);
    Autor DodajAutora(string ime);
    void ObrisiAutora(int id);
}

using BookFair.Core.DAO;
using BookFair.Core.Models;
using BookFair.Core.Services;
using BookFair.Core.Utils;

namespace BookFair.WPF.Controllers;

public class KnjigaController
{
    private readonly KnjigaService _knjigaService;
    private readonly IzdavacService _izdavacService;

    private readonly KupovinaService _kupovine;

    public KnjigaController()
    {
        string dataDirectory = DataPath.GetDataDirectory();

        _kupovine = new KupovinaService(new KupovinaDAO(dataDirectory));
        KnjigaDAO knjigaDAO = new(dataDirectory);
        AutorKnjigaDAO autorKnjigaDAO = new(dataDirectory);

        _knjigaService = new KnjigaService(
            knjigaDAO, autorKnjigaDAO);
        _izdavacService = new IzdavacService(new IzdavacDAO(dataDirectory));
    }

    public List<Izdavac> GetIzdavaci()
    {
        return _izdavacService.GetAll();
    }

    public Knjiga? GetByISBN(string isbn)
    {
        return _knjigaService.GetAll().FirstOrDefault(k => k.ISBN == isbn);
    }

    public bool Add(Knjiga knjiga)
    {
        return _knjigaService.Add(knjiga);
    }

    public bool Update(Knjiga knjiga)
    {
        return _knjigaService.Update(knjiga);
    }

    public bool Delete(string isbn, out string poruka)
    {
        if (_kupovine.GetAll().Any(k => k.ISBN == isbn))
        {
            poruka = "Knjiga ima evidentirane kupovine i ne može se obrisati.";
            return false;
        }

        bool obrisana = _knjigaService.Delete(isbn);
        poruka = obrisana ? string.Empty : "Knjiga više ne postoji.";
        return obrisana;
    }

    public List<Knjiga> GetAll()
    {
        return _knjigaService.GetAll();
    }
}
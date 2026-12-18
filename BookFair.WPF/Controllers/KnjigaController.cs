using BookFair.Core.DAO;
using BookFair.Core.Models;
using BookFair.Core.Services;
using BookFair.Core.Utils;

namespace BookFair.WPF.Controllers;

public class KnjigaController
{
    private readonly KnjigaService _knjigaService;
    private readonly IzdavacService _izdavacService;

    public KnjigaController()
    {
        string dataDirectory = DataPath.GetDataDirectory();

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

    public List<Knjiga> GetAll()
    {
        return _knjigaService.GetAll();
    }
}
using BookFair.Core.DAO;
using BookFair.Core.Models;
using BookFair.Core.Services;
using BookFair.Core.Utils;

namespace BookFair.WPF.Controllers;

public class KnjigaController
{
    private readonly KnjigaService _knjigaService;

    public KnjigaController()
    {
        string dataDirectory = DataPath.GetDataDirectory();

        KnjigaDAO knjigaDAO = new(dataDirectory);
        AutorKnjigaDAO autorKnjigaDAO = new(dataDirectory);

        _knjigaService = new KnjigaService(
            knjigaDAO, autorKnjigaDAO);
    }

    public List<Knjiga> GetAll()
    {
        return _knjigaService.GetAll();
    }
}
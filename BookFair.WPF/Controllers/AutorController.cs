using BookFair.Core.DAO;
using BookFair.Core.Models;
using BookFair.Core.Services;
using BookFair.Core.Utils;

namespace BookFair.WPF.Controllers;

public class AutorController
{
    private readonly AutorService _autorService;

    public AutorController()
    {
        string dataDirectory = DataPath.GetDataDirectory();

        AutorDAO autorDAO = new(dataDirectory);
        AutorKnjigaDAO autorKnjigaDAO = new(dataDirectory);

        _autorService = new AutorService(
            autorDAO, autorKnjigaDAO);
    }

    public List<Autor> GetAll()
    {
        return _autorService.GetAll();
    }
}
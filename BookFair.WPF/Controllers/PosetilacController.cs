using BookFair.Core.DAO;
using BookFair.Core.Models;
using BookFair.Core.Services;
using BookFair.Core.Utils;

namespace BookFair.WPF.Controllers;

public class PosetilacController
{
    private readonly PosetilacService _posetilacService;

    public PosetilacController()
    {
        string dataDirectory = DataPath.GetDataDirectory();
        PosetilacDAO posetilacDAO = new(dataDirectory);
        _posetilacService = new PosetilacService(posetilacDAO);
    }

    public List<Posetilac> GetAll()
    {
        return _posetilacService.GetAll();
    }

    public bool Add(Posetilac posetilac)
    {
        return _posetilacService.Add(posetilac);
    }

    public Posetilac? GetByBrojClanskeKarte(string brojClanskeKarte)
    {
        return _posetilacService.GetAll()
            .FirstOrDefault(p => p.BrojClanskeKarte == brojClanskeKarte);
    }

    public bool Update(Posetilac posetilac)
    {
        return _posetilacService.Update(posetilac);
    }
}

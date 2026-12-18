using BookFair.Core.DAO;
using BookFair.Core.Models;
using BookFair.Core.Services;
using BookFair.Core.Utils;

namespace BookFair.WPF.Controllers;

public class PosetilacController
{
    private readonly PosetilacService _posetilacService;

    private readonly KupovinaService _kupovinaService;

    public PosetilacController()
    {
        string dataDirectory = DataPath.GetDataDirectory();
        PosetilacDAO posetilacDAO = new(dataDirectory);
        _posetilacService = new PosetilacService(posetilacDAO);
        _kupovinaService = new KupovinaService(new KupovinaDAO(dataDirectory));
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

    public bool Delete(string brojClanskeKarte, out string poruka)
    {
        if (_kupovinaService.GetAll().Any(k => k.BrojClanskeKarte == brojClanskeKarte))
        {
            poruka = "Posetilac ima evidentirane kupovine i ne može se obrisati.";
            return false;
        }

        if (!_posetilacService.Delete(brojClanskeKarte))
        {
            poruka = "Posetilac više ne postoji.";
            return false;
        }

        poruka = string.Empty;
        return true;
    }
}

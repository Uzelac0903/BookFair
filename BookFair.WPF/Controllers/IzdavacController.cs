using BookFair.Core.DAO;
using BookFair.Core.Models;
using BookFair.Core.Services;
using BookFair.Core.Utils;

namespace BookFair.WPF.Controllers;

public class IzdavacController
{
    private readonly IzdavacService _service =
        new(new IzdavacDAO(DataPath.GetDataDirectory()));

    public List<Izdavac> GetAll() => _service.GetAll();

    public bool Add(string sifra, string naziv)
    {
        return _service.Add(new Izdavac { Sifra = sifra, Naziv = naziv });
    }
}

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

    public bool Add(Autor autor)
    {
        autor.BrojLicneKarte = autor.BrojLicneKarte.Trim();
        return _autorService.Add(autor);
    }

    public bool Update(Autor autor) => _autorService.Update(autor);

    public bool Delete(string brojKarte, out string poruka)
    {
        var izdavaci = new IzdavacService(new IzdavacDAO(DataPath.GetDataDirectory()));
        if (izdavaci.GetAll().Any(i => i.SefBrojLicneKarte == brojKarte))
        {
            poruka = "Autor je šef izdavača. Prvo promenite šefa.";
            return false;
        }

        bool obrisan = _autorService.Delete(brojKarte);
        poruka = obrisan ? string.Empty : "Autor više ne postoji.";
        return obrisan;
    }

    public List<Autor> GetAll()
    {
        return _autorService.GetAll();
    }
}
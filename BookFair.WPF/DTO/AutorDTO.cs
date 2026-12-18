using BookFair.Core.Models;

namespace BookFair.WPF.DTO;

public class AutorDTO
{
    public string Ime { get; set; }
    public string Prezime { get; set; }
    public string BrojLicneKarte { get; set; }
    public DateTime DatumRodjenja { get; set; }
    public string Email { get; set; }

    public AutorDTO(Autor autor)
    {
        Ime = autor.Ime;
        Prezime = autor.Prezime;
        BrojLicneKarte = autor.BrojLicneKarte;
        DatumRodjenja = autor.DatumRodjenja;
        Email = autor.Email;
    }
}
using BookFair.Core.Models;

namespace BookFair.WPF.DTO;

public class KnjigaDTO
{
    public string ISBN { get; set; }
    public string Naziv { get; set; }
    public decimal Cena { get; set; }
    public int GodinaIzdanja { get; set; }
    public string Zanr { get; set; }

    public KnjigaDTO(Knjiga knjiga)
    {
        ISBN = knjiga.ISBN;
        Naziv = knjiga.Naziv;
        Cena = knjiga.Cena;
        GodinaIzdanja = knjiga.GodinaIzdanja;
        Zanr = knjiga.Zanr;
    }
}
using BookFair.Core.Models;

namespace BookFair.WPF.DTO;

public class PosetilacDTO
{
    public string BrojClanskeKarte { get; set; }
    public string Ime { get; set; }
    public string Prezime { get; set; }
    public string Adresa { get; set; }
    public StatusPosetioca Status { get; set; }

    public PosetilacDTO(Posetilac posetilac)
    {
        BrojClanskeKarte = posetilac.BrojClanskeKarte;
        Ime = posetilac.Ime;
        Prezime = posetilac.Prezime;
        Status = posetilac.Status;

        var adresa = posetilac.Adresa;
        var ulicaIBroj = $"{adresa.Ulica} {adresa.Broj}".Trim();
        Adresa = string.Join(", ", new[] { ulicaIBroj, adresa.Grad, adresa.Drzava }
            .Where(deo => !string.IsNullOrWhiteSpace(deo)));
    }
}

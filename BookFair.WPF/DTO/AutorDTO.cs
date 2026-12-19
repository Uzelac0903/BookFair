using BookFair.Core.Models;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
namespace BookFair.WPF.DTO;

public class AutorDTO : INotifyPropertyChanged, IDataErrorInfo
{
    private string _ime = string.Empty;
    private string _prezime = string.Empty;
    private DateTime? _datumRodjenja;
    private string _ulica = string.Empty;
    private string _broj = string.Empty;
    private string _grad = string.Empty;
    private string _drzava = string.Empty;
    private string _telefon = string.Empty;
    private string _email = string.Empty;
    private string _brojLicneKarte = string.Empty;
    private string _godineIskustva = string.Empty;

    public string Ime
    {
        get => _ime;
        set => SetProperty(ref _ime, value);
    }

    public string Prezime
    {
        get => _prezime;
        set => SetProperty(ref _prezime, value);
    }

    public DateTime? DatumRodjenja
    {
        get => _datumRodjenja;
        set => SetProperty(ref _datumRodjenja, value);
    }

    public string Ulica
    {
        get => _ulica;
        set => SetProperty(ref _ulica, value);
    }

    public string Broj
    {
        get => _broj;
        set => SetProperty(ref _broj, value);
    }

    public string Grad
    {
        get => _grad;
        set => SetProperty(ref _grad, value);
    }

    public string Drzava
    {
        get => _drzava;
        set => SetProperty(ref _drzava, value);
    }

    public string Telefon
    {
        get => _telefon;
        set => SetProperty(ref _telefon, value);
    }

    public string Email
    {
        get => _email;
        set => SetProperty(ref _email, value);
    }

    public string BrojLicneKarte
    {
        get => _brojLicneKarte;
        set => SetProperty(ref _brojLicneKarte, value);
    }

    public string GodineIskustva
    {
        get => _godineIskustva;
        set => SetProperty(ref _godineIskustva, value);
    }
    public AutorDTO()
    {
    }

    public AutorDTO(Autor autor)
    {
        Ime = autor.Ime;
        Prezime = autor.Prezime;
        DatumRodjenja = autor.DatumRodjenja;

        Ulica = autor.Adresa.Ulica;
        Broj = autor.Adresa.Broj;
        Grad = autor.Adresa.Grad;
        Drzava = autor.Adresa.Drzava;

        Telefon = autor.Telefon;
        Email = autor.Email;
        BrojLicneKarte = autor.BrojLicneKarte;
        GodineIskustva = autor.GodineIskustva.ToString();
    }

    public Autor ToAutor()
    {
        return new Autor
        {
            Ime = Ime,
            Prezime = Prezime,
            DatumRodjenja = DatumRodjenja.Value,

            Adresa = new Adresa
            {
                Ulica = Ulica,
                Broj = Broj,
                Grad = Grad,
                Drzava = Drzava
            },

            Telefon = Telefon,
            Email = Email,
            BrojLicneKarte = BrojLicneKarte,
            GodineIskustva = int.Parse(GodineIskustva)
        };
    }
    public event PropertyChangedEventHandler? PropertyChanged;

    protected virtual void OnPropertyChanged(
        [CallerMemberName] string? name = null)
    {
        PropertyChanged?.Invoke(
            this, new PropertyChangedEventArgs(name));
    }
    private void SetProperty<T>(ref T field, T value,
    [CallerMemberName] string? name = null)
    {
        if (!EqualityComparer<T>.Default.Equals(field, value))
        {
            field = value;
            OnPropertyChanged(name);
            OnPropertyChanged(nameof(IsValid));
        }
    }
    public string Error => string.Empty;

    public string this[string columnName]
    {
        get
        {
            // Serializer koristi | između polja i po jedan red za svakog autora.
            string? unos = columnName switch
            {
                nameof(Ime) => Ime,
                nameof(Prezime) => Prezime,
                nameof(Ulica) => Ulica,
                nameof(Broj) => Broj,
                nameof(Grad) => Grad,
                nameof(Drzava) => Drzava,
                nameof(Telefon) => Telefon,
                nameof(Email) => Email,
                nameof(BrojLicneKarte) => BrojLicneKarte,
                _ => null
            };
            if (unos != null && (unos.Contains('|') || unos.Contains('\r') || unos.Contains('\n')))
                return "Uklonite znak | ili prelom reda.";

            if (columnName == "Ime")
            {
                if (string.IsNullOrWhiteSpace(Ime))
                    return "Ime je obavezno.";
            }
            else if (columnName == "Prezime")
            {
                if (string.IsNullOrWhiteSpace(Prezime))
                    return "Prezime je obavezno.";
            }
            else if (columnName == "DatumRodjenja")
            {
                if (DatumRodjenja == null)
                    return "Datum rođenja je obavezan.";

                if (DatumRodjenja.Value > DateTime.Today)
                    return "Datum rođenja ne može biti u budućnosti.";
            }
            else if (columnName == "Ulica")
            {
                if (string.IsNullOrWhiteSpace(Ulica))
                    return "Ulica je obavezna.";
            }
            else if (columnName == "Broj")
            {
                if (string.IsNullOrWhiteSpace(Broj))
                    return "Broj je obavezan.";
            }
            else if (columnName == "Grad")
            {
                if (string.IsNullOrWhiteSpace(Grad))
                    return "Grad je obavezan.";
            }
            else if (columnName == "Drzava")
            {
                if (string.IsNullOrWhiteSpace(Drzava))
                    return "Država je obavezna.";
            }
            else if (columnName == "Telefon")
            {
                if (string.IsNullOrWhiteSpace(Telefon))
                    return "Telefon je obavezan.";

                if (!Regex.IsMatch(Telefon, @"^\+?[0-9 /-]+$")
                    || !Regex.IsMatch(Telefon, @"[0-9]"))
                    return "Neispravan format telefona.";
            }
            else if (columnName == "Email")
            {
                if (string.IsNullOrWhiteSpace(Email))
                    return "Email je obavezan.";

                if (!Regex.IsMatch(Email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
                    return "Neispravan format email adrese.";
            }
            else if (columnName == "BrojLicneKarte")
            {
                if (string.IsNullOrWhiteSpace(BrojLicneKarte))
                    return "Broj lične karte je obavezan.";
            }
            else if (columnName == "GodineIskustva")
            {
                if (!int.TryParse(GodineIskustva, out int godine)
                    || godine < 0)
                    return "Unesite nenegativan ceo broj.";
            }

            return string.Empty;
        }
    }
    private readonly string[] _validatedProperties =
{
    "Ime",
    "Prezime",
    "DatumRodjenja",
    "Ulica",
    "Broj",
    "Grad",
    "Drzava",
    "Telefon",
    "Email",
    "BrojLicneKarte",
    "GodineIskustva"
};

    public bool IsValid
    {
        get
        {
            foreach (string property in _validatedProperties)
            {
                if (!string.IsNullOrEmpty(this[property]))
                    return false;
            }

            return true;
        }
    }
}
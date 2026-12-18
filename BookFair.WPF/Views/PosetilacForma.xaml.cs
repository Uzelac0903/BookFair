using System.Globalization;
using System.IO;
using System.Net.Mail;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Markup;
using BookFair.Core.Models;
using BookFair.WPF.Controllers;

namespace BookFair.WPF.Views;

public partial class PosetilacForma : UserControl
{
    private PosetilacController? _controller;
    private Posetilac? _original;
    private readonly TextBox[] _polja;

    public PosetilacForma()
    {
        InitializeComponent();
        _polja = [Ime, Prezime, Ulica, Broj, Grad, Drzava, Telefon, Email, Karta, Godina];
        Datum.Language = XmlLanguage.GetLanguage(CultureInfo.CurrentCulture.IetfLanguageTag);
        Datum.DisplayDateEnd = DateTime.Today;
        Status.ItemsSource = Enum.GetValues<StatusPosetioca>();
        Status.SelectedItem = StatusPosetioca.Redovan;

        AddHandler(TextBoxBase.TextChangedEvent, new TextChangedEventHandler(UnosPromenjen), true);
        Datum.SelectedDateChanged += (_, _) => Dispatcher.InvokeAsync(() => { ProveriUnos(); });
        Status.SelectionChanged += UnosPromenjen;
        ProveriUnos();
    }

    public void Postavi(PosetilacController controller, Posetilac? original = null)
    {
        _controller = controller;
        _original = original;
        if (original == null)
            return;

        Karta.IsReadOnly = true;
        Karta.Text = original.BrojClanskeKarte;
        Ime.Text = original.Ime;
        Prezime.Text = original.Prezime;
        Datum.SelectedDate = original.DatumRodjenja.Date;
        Ulica.Text = original.Adresa.Ulica;
        Broj.Text = original.Adresa.Broj;
        Grad.Text = original.Adresa.Grad;
        Drzava.Text = original.Adresa.Drzava;
        Telefon.Text = original.KontaktTelefon;
        Email.Text = original.Email;
        Godina.Text = original.TrenutnaGodinaClanstva.ToString();
        Status.SelectedItem = original.Status;
        ProveriUnos();
    }

    private void UnosPromenjen(object sender, RoutedEventArgs e) => ProveriUnos();

    private string? Greska()
    {
        if (_polja.Any(p => string.IsNullOrWhiteSpace(p.Text)) || Status.SelectedItem == null)
            return "Popunite sva polja.";

        if (_polja.Any(p => p.Text.IndexOfAny(['|', '\r', '\n']) >= 0))
            return "Polja ne smeju sadržati znak | ili novi red.";

        if (!DateTime.TryParse(Datum.Text, CultureInfo.CurrentCulture, DateTimeStyles.None, out var datum)
            || datum.Date > DateTime.Today || Datum.SelectedDate?.Date != datum.Date)
            return "Izaberite važeći datum rođenja.";

        if (!MailAddress.TryCreate(Email.Text.Trim(), out var email) || email.Address != Email.Text.Trim())
            return "Unesite ispravnu e-mail adresu.";

        string telefon = Telefon.Text.Trim();
        if (!telefon.Any(char.IsDigit) || telefon.Any(c => !char.IsDigit(c) && !"+ ()-/".Contains(c)))
            return "Proverite broj telefona.";

        if (!int.TryParse(Godina.Text, out int godina) || godina < 1)
            return "Godina članstva mora biti pozitivan ceo broj.";

        return null;
    }

    private bool ProveriUnos()
    {
        string? greska = Greska();
        Poruka.Text = greska ?? string.Empty;
        Potvrdi.IsEnabled = greska == null;
        return Potvrdi.IsEnabled;
    }

    private void Potvrdi_Click(object sender, RoutedEventArgs e)
    {
        if (_controller == null || !ProveriUnos())
            return;

        var posetilac = new Posetilac
        {
            Ime = Ime.Text.Trim(),
            Prezime = Prezime.Text.Trim(),
            DatumRodjenja = Datum.SelectedDate!.Value.Date,
            Adresa = new Adresa
            {
                Id = _original?.Adresa.Id ?? 0,
                Ulica = Ulica.Text.Trim(),
                Broj = Broj.Text.Trim(),
                Grad = Grad.Text.Trim(),
                Drzava = Drzava.Text.Trim()
            },
            KontaktTelefon = Telefon.Text.Trim(),
            Email = Email.Text.Trim(),
            BrojClanskeKarte = _original?.BrojClanskeKarte ?? Karta.Text.Trim(),
            TrenutnaGodinaClanstva = int.Parse(Godina.Text),
            Status = (StatusPosetioca)Status.SelectedItem,
            ProsecnaOcenaRecenzija = _original?.ProsecnaOcenaRecenzija ?? 0,
            KupljeneKnjige = _original?.KupljeneKnjige ?? new(),
            ListaZelja = _original?.ListaZelja ?? new()
        };

        try
        {
            if (_original != null)
            {
                if (!_controller.Update(posetilac))
                {
                    Poruka.Text = "Posetilac više ne postoji. Osvežite tabelu.";
                    return;
                }
            }
            else if (!_controller.Add(posetilac))
            {
                Karta.Focus();
                Karta.SelectAll();
                Poruka.Text = "Broj članske karte već postoji. Unesite drugi broj.";
                return;
            }
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            MessageBox.Show(Window.GetWindow(this), ex.Message, "Čuvanje nije uspelo", MessageBoxButton.OK, MessageBoxImage.Error);
            return;
        }

        Window.GetWindow(this).DialogResult = true;
    }
}

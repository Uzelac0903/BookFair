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

public partial class AddPosetilac : Window
{
    private readonly PosetilacController _controller;
    private readonly TextBox[] _polja;

    public AddPosetilac(PosetilacController controller)
    {
        InitializeComponent();
        _controller = controller;
        _polja = [Ime, Prezime, Ulica, Broj, Grad, Drzava, Telefon, Email, Karta, Godina];
        MaxHeight = SystemParameters.WorkArea.Height;
        Datum.Language = XmlLanguage.GetLanguage(CultureInfo.CurrentCulture.IetfLanguageTag);
        Datum.DisplayDateEnd = DateTime.Today;
        Status.ItemsSource = Enum.GetValues<StatusPosetioca>();
        Status.SelectedItem = StatusPosetioca.Redovan;

        AddHandler(TextBoxBase.TextChangedEvent, new TextChangedEventHandler(UnosPromenjen), true);
        Datum.SelectedDateChanged += (_, _) => Dispatcher.InvokeAsync(() => { ProveriUnos(); });
        Status.SelectionChanged += UnosPromenjen;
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
        if (!ProveriUnos())
            return;

        var posetilac = new Posetilac
        {
            Ime = Ime.Text.Trim(),
            Prezime = Prezime.Text.Trim(),
            DatumRodjenja = Datum.SelectedDate!.Value.Date,
            Adresa = new Adresa
            {
                Ulica = Ulica.Text.Trim(),
                Broj = Broj.Text.Trim(),
                Grad = Grad.Text.Trim(),
                Drzava = Drzava.Text.Trim()
            },
            KontaktTelefon = Telefon.Text.Trim(),
            Email = Email.Text.Trim(),
            BrojClanskeKarte = Karta.Text.Trim(),
            TrenutnaGodinaClanstva = int.Parse(Godina.Text),
            Status = (StatusPosetioca)Status.SelectedItem
        };

        try
        {
            if (!_controller.Add(posetilac))
            {
                Karta.Focus();
                Karta.SelectAll();
                Poruka.Text = "Broj članske karte već postoji. Unesite drugi broj.";
                return;
            }
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            MessageBox.Show(this, ex.Message, "Čuvanje nije uspelo", MessageBoxButton.OK, MessageBoxImage.Error);
            return;
        }

        DialogResult = true;
    }
}

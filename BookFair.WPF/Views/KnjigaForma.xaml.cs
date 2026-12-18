using System.Globalization;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using BookFair.Core.Models;
using BookFair.WPF.Controllers;

namespace BookFair.WPF.Views;

public partial class KnjigaForma : Window
{
    private readonly KnjigaController _controller;
    private readonly string? _originalniIsbn;

    public KnjigaForma(KnjigaController controller, Knjiga? original = null)
    {
        InitializeComponent();
        MaxHeight = SystemParameters.WorkArea.Height;
        _controller = controller;
        _originalniIsbn = original?.ISBN;
        Izdavaci.ItemsSource = controller.GetIzdavaci();

        if (original != null)
        {
            Title = "Izmena knjige";
            Isbn.Text = original.ISBN;
            Isbn.IsReadOnly = true;
            Naziv.Text = original.Naziv;
            Zanr.Text = original.Zanr;
            Godina.Text = original.GodinaIzdanja.ToString();
            Cena.Text = original.Cena.ToString(CultureInfo.CurrentCulture);
            Strane.Text = original.BrojStrana.ToString();
            Izdavaci.SelectedValue = original.Izdavac?.Sifra ?? original.IzdavacSifra;
        }

        foreach (TextBox polje in new[] { Isbn, Naziv, Zanr, Godina, Cena, Strane })
            polje.TextChanged += (_, _) => ProveriUnos();

        Izdavaci.SelectionChanged += (_, _) => ProveriUnos();
        ProveriUnos();
    }

    private string? Procitaj(out Knjiga? knjiga)
    {
        knjiga = null;
        if (Izdavaci.Items.Count == 0)
            return "Prvo dodajte izdavača u sistem.";
        foreach (var polje in new[] { Isbn, Naziv, Zanr })
        {
            if (string.IsNullOrWhiteSpace(polje.Text))
                return "Unesite ISBN, naziv i žanr.";
            if (polje.Text.IndexOfAny(['|', '\n', '\r']) >= 0)
                return "Polja ne smeju sadržati znak | ili novi red.";
        }

        if (!int.TryParse(Godina.Text, out int godina) || godina <= 0)
            return "Godina izdanja mora biti pozitivan ceo broj.";
        if (!decimal.TryParse(Cena.Text.Trim().Replace(',', '.'),
                NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out decimal cena))
            return "Unesite nenegativnu cenu bez separatora hiljada.";
        if (!int.TryParse(Strane.Text, out int strane) || strane <= 0)
            return "Broj strana mora biti pozitivan ceo broj.";
        if (Izdavaci.SelectedItem is not Izdavac izdavac)
            return "Izaberite izdavača.";

        knjiga = new Knjiga
        {
            ISBN = _originalniIsbn ?? Isbn.Text.Trim(),
            Naziv = Naziv.Text.Trim(),
            Zanr = Zanr.Text.Trim(),
            GodinaIzdanja = godina,
            Cena = cena,
            BrojStrana = strane,
            IzdavacSifra = izdavac.Sifra
        };
        return null;
    }

    private Knjiga? ProveriUnos()
    {
        Poruka.Text = Procitaj(out var knjiga) ?? string.Empty;
        Potvrdi.IsEnabled = knjiga != null;
        return knjiga;
    }

    private void Potvrdi_Click(object sender, RoutedEventArgs e)
    {
        var knjiga = ProveriUnos();
        if (knjiga == null)
            return;

        try
        {
            bool sacuvano = _originalniIsbn == null
                ? _controller.Add(knjiga)
                : _controller.Update(knjiga);
            if (!sacuvano)
            {
                Poruka.Text = _originalniIsbn == null
                    ? "Knjiga sa tim ISBN-om već postoji."
                    : "Knjiga više ne postoji. Osvežite tabelu.";
                return;
            }

            DialogResult = true;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            MessageBox.Show(this, ex.Message, "Čuvanje nije uspelo", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }
}

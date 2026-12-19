using System.Collections.ObjectModel;
using System.IO;
using System.Windows;
using BookFair.Core.Models;
using BookFair.WPF.Controllers;

namespace BookFair.WPF.Views;

public partial class IzdavaciProzor : Window
{
    private readonly IzdavacController _controller;
    private readonly ObservableCollection<Izdavac> _izdavaci;

    public IzdavaciProzor(IzdavacController controller)
    {
        InitializeComponent();
        _controller = controller;
        _izdavaci = new(controller.GetAll());
        Tabela.ItemsSource = _izdavaci;
        Sifra.TextChanged += (_, _) => ProveriUnos();
        Naziv.TextChanged += (_, _) => ProveriUnos();
    }

    private void ProveriUnos()
    {
        string sifra = Sifra.Text.Trim();
        string naziv = Naziv.Text.Trim();
        bool nedozvoljenZnak = (sifra + naziv).IndexOfAny(['|', '\r', '\n']) >= 0;
        Poruka.Text = nedozvoljenZnak ? "Unos ne sme sadržati znak | ili novi red." : string.Empty;
        Dodaj.IsEnabled = !nedozvoljenZnak && sifra.Length > 0 && naziv.Length > 0;
    }

    private void Dodaj_Click(object sender, RoutedEventArgs e)
    {
        string sifra = Sifra.Text.Trim();
        string naziv = Naziv.Text.Trim();
        try
        {
            if (!_controller.Add(sifra, naziv))
            {
                Poruka.Text = "Izdavač sa ovom šifrom već postoji.";
                Sifra.Focus();
                Sifra.SelectAll();
                return;
            }

            var izdavac = new Izdavac { Sifra = sifra, Naziv = naziv };
            _izdavaci.Add(izdavac);
            Tabela.SelectedItem = izdavac;
            Tabela.ScrollIntoView(izdavac);
            Sifra.Clear();
            Naziv.Clear();
            Sifra.Focus();
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or IndexOutOfRangeException)
        {
            MessageBox.Show(this, ex.Message, "Čuvanje nije uspelo", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }
}

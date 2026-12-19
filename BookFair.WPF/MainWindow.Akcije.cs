using System.IO;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows;
using BookFair.WPF.DTO;
using BookFair.WPF.Views;

namespace BookFair.WPF;

public partial class MainWindow
{
    private void SaProveromPodataka(Action akcija)
    {
        try
        {
            akcija();
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException
            or FormatException or IndexOutOfRangeException or OverflowException or ArgumentException)
        {
            MessageBox.Show(this, ex.Message, "Greška pri radu sa podacima",
                MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private void IzmeniAutora()
    {
        if (AutoriDataGrid.SelectedItem is not AutorDTO red)
        {
            MessageBox.Show(this, "Izaberite autora u tabeli.", "Izmena autora");
            return;
        }
        var original = _autorController.GetAll()
            .FirstOrDefault(a => a.BrojLicneKarte == red.BrojLicneKarte);
        if (original == null)
        {
            MessageBox.Show(this, "Autor više ne postoji.");
            UcitajAutore();
            return;
        }
        var dijalog = new AddAutor(_autorController, original) { Owner = this };
        if (dijalog.ShowDialog() == true)
            UcitajAutore();
    }

    private bool PotvrdaBrisanja(string opis) =>
        MessageBox.Show(this, $"Da li želite da obrišete {opis}?", "Potvrda brisanja",
            MessageBoxButton.YesNo, MessageBoxImage.Warning, MessageBoxResult.No)
        == MessageBoxResult.Yes;

    private void Delete_Click(object sender, RoutedEventArgs e)
    {
        SaProveromPodataka(() =>
        {
            if (PosetiociTab.IsSelected)
                DeletePosetilac_Click(sender, e);
            else if (AutoriTab.IsSelected)
                ObrisiAutora();
            else if (KnjigeTab.IsSelected)
                ObrisiKnjigu();
        });
    }

    private void ObrisiAutora()
    {
        if (AutoriDataGrid.SelectedItem is not AutorDTO red)
        {
            MessageBox.Show(this, "Izaberite autora u tabeli.", "Brisanje autora");
            return;
        }
        if (!PotvrdaBrisanja($"autora {red.Ime} {red.Prezime} ({red.BrojLicneKarte})"))
            return;
        if (!_autorController.Delete(red.BrojLicneKarte, out string poruka))
            MessageBox.Show(this, poruka, "Brisanje autora");
        UcitajAutore();
    }

    private void ObrisiKnjigu()
    {
        if (KnjigeDataGrid.SelectedItem is not KnjigaDTO red)
        {
            MessageBox.Show(this, "Izaberite knjigu u tabeli.", "Brisanje knjige");
            return;
        }
        if (!PotvrdaBrisanja($"knjigu „{red.Naziv}“ (ISBN {red.ISBN})"))
            return;
        if (!_knjigaController.Delete(red.ISBN, out string poruka))
            MessageBox.Show(this, poruka, "Brisanje knjige");
        UcitajKnjige();
    }
    private void PonistiPretragu(DataGrid tabela)
    {
        if (tabela.Items.Filter == null)
            return;
        tabela.Items.Filter = null;
        SearchTextBox.Clear();
    }

    private void PromenaTaba(object sender, SelectionChangedEventArgs e)
    {
        if (!IsLoaded || e.OriginalSource != MainTabControl || MainTabControl.SelectedItem == null)
            return;
        bool knjige = KnjigeTab.IsSelected;
        SearchTextBox.Clear();
        SearchTextBox.ToolTip = knjige ? "Deo naziva ili ISBN"
            : "Prezime ili prezime, ime. Za posetioce može i broj karte, ime, prezime.";
        if (MainTabControl.SelectedItem is TabItem { Content: DataGrid tabela })
            tabela.Items.Filter = null;
    }

    private void Precice(object sender, KeyEventArgs e)
    {
        if (Keyboard.Modifiers == ModifierKeys.Control)
        {
            if (e.Key == Key.F)
            {
                SearchTextBox.Focus();
                SearchTextBox.SelectAll();
            }
            else if (e.Key == Key.N && AddButton.IsEnabled)
                Add_Click(sender, e);
            else if (e.Key == Key.E && EditButton.IsEnabled)
                EditEntitet_Click(sender, e);
            else
                return;
        }
        else if (Keyboard.Modifiers == ModifierKeys.None && e.Key == Key.Enter
            && SearchTextBox.IsKeyboardFocusWithin)
            Pretrazi_Click(sender, e);
        else if (Keyboard.Modifiers == ModifierKeys.None && e.Key == Key.Delete
            && MainTabControl.SelectedItem is TabItem { Content: DataGrid grid } && grid.IsKeyboardFocusWithin)
            Delete_Click(sender, e);
        else
            return;
        e.Handled = true;
    }

    private void Pretrazi_Click(object sender, RoutedEventArgs e)
    {
        if (MainTabControl.SelectedItem is not TabItem { Content: DataGrid tabela })
            return;
        string upit = SearchTextBox.Text.Trim();
        if (upit.Length == 0)
        {
            tabela.Items.Filter = null;
            return;
        }

        static bool Ima(string tekst, string deo) =>
            tekst.Contains(deo, StringComparison.CurrentCultureIgnoreCase);

        if (KnjigeTab.IsSelected)
        {
            tabela.Items.Filter = red => red is KnjigaDTO k &&
                (Ima(k.Naziv, upit) || Ima(k.ISBN, upit));
            return;
        }

        string[] reci = upit.Split(',', StringSplitOptions.TrimEntries);
        if (reci.Length > (AutoriTab.IsSelected ? 2 : 3) || reci.Any(string.IsNullOrWhiteSpace))
        {
            MessageBox.Show(this, SearchTextBox.ToolTip.ToString() ?? "Proverite upit.", "Pretraga");
            return;
        }
        bool PunoIme(string prezime, string ime) =>
            Ima(prezime, reci[0]) && (reci.Length == 1 || Ima(ime, reci[1]));

        tabela.Items.Filter = red => red switch
        {
            AutorDTO a => PunoIme(a.Prezime, a.Ime),
            PosetilacDTO p when reci.Length == 3 => Ima(p.BrojClanskeKarte, reci[0])
                && Ima(p.Ime, reci[1]) && Ima(p.Prezime, reci[2]),
            PosetilacDTO p => PunoIme(p.Prezime, p.Ime),
            _ => false
        };
    }
}

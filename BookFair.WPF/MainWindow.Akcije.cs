using System.IO;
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
}

using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Collections.ObjectModel;
using BookFair.Core.Models;
using BookFair.WPF.Controllers;
using BookFair.WPF.DTO;
using BookFair.WPF.Views;
namespace BookFair.WPF
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public ObservableCollection<AutorDTO> Autori { get; set; } 
            = new ObservableCollection<AutorDTO>();

        private readonly AutorController _autorController;

        public ObservableCollection<KnjigaDTO> Knjige { get; set; }
    = new ObservableCollection<KnjigaDTO>();

        private readonly KnjigaController _knjigaController;

        public ObservableCollection<PosetilacDTO> Posetioci { get; } = new();
        private readonly PosetilacController _posetilacController = new();

        private void UcitajPosetioce()
        {
            PonistiPretragu(PosetiociDataGrid);
            Posetioci.Clear();

            foreach (Posetilac posetilac in _posetilacController.GetAll())
            {
                Posetioci.Add(new PosetilacDTO(posetilac));
            }
        }

        public MainWindow()
        {
            InitializeComponent();

            Width = SystemParameters.PrimaryScreenWidth * 0.75;
            Height = SystemParameters.PrimaryScreenHeight * 0.75;

            _autorController = new AutorController();
            _knjigaController = new KnjigaController();

            DataContext = this;
            SearchTextBox.ToolTip = "Prezime ili prezime, ime. Za posetioce može i broj karte, ime, prezime.";
            UcitajPosetioce();
            UcitajAutore();
            UcitajKnjige();
        }
        private void UcitajAutore()
        {
            PonistiPretragu(AutoriDataGrid);
            Autori.Clear();

            foreach (Autor autor in _autorController.GetAll())
            {
                Autori.Add(new AutorDTO(autor));
            }
        }
        private void UcitajKnjige()
        {
            PonistiPretragu(KnjigeDataGrid);
            Knjige.Clear();

            foreach (Knjiga knjiga in _knjigaController.GetAll())
            {
                Knjige.Add(new KnjigaDTO(knjiga));
            }
        }

        private void DeletePosetilac_Click(object sender, RoutedEventArgs e)
        {
            if (MainTabControl.SelectedItem != PosetiociTab)
                return;

            const string naslov = "Brisanje posetioca";
            if (PosetiociDataGrid.SelectedItem is not PosetilacDTO izabrani)
            {
                MessageBox.Show(this, "Izaberite posetioca u tabeli.", naslov);
                return;
            }

            var potvrda = MessageBox.Show(this,
                $"Da li želite da obrišete posetioca {izabrani.Ime} {izabrani.Prezime} " +
                $"({izabrani.BrojClanskeKarte})?",
                naslov, MessageBoxButton.YesNo, MessageBoxImage.Warning, MessageBoxResult.No);

            if (potvrda != MessageBoxResult.Yes)
                return;

            try
            {
                if (_posetilacController.Delete(izabrani.BrojClanskeKarte, out string poruka))
                    Posetioci.Remove(izabrani);
                else
                {
                    MessageBox.Show(this, poruka, naslov);
                    UcitajPosetioce();
                }
            }
            catch (Exception ex) when (ex is System.IO.IOException or UnauthorizedAccessException
                or FormatException or IndexOutOfRangeException or ArgumentException or OverflowException)
            {
                MessageBox.Show(this, $"Greška pri radu sa podacima: {ex.Message}",
                    naslov, MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void OtvoriKnjigu(bool izmena)
        {
            try
            {
                Knjiga? knjiga = null;
                if (izmena)
                {
                    if (KnjigeDataGrid.SelectedItem is not KnjigaDTO izabrana)
                    {
                        MessageBox.Show(this, "Izaberite knjigu u tabeli.", "Izmena knjige");
                        return;
                    }

                    knjiga = _knjigaController.GetByISBN(izabrana.ISBN);
                    if (knjiga == null)
                    {
                        UcitajKnjige();
                        MessageBox.Show(this, "Knjiga više ne postoji.", "Izmena knjige");
                        return;
                    }
                }

                var prozor = new KnjigaForma(_knjigaController, knjiga) { Owner = this };
                if (prozor.ShowDialog() == true)
                    UcitajKnjige();
            }
            catch (Exception ex) when (ex is System.IO.IOException or UnauthorizedAccessException
                or FormatException or OverflowException or IndexOutOfRangeException)
            {
                MessageBox.Show(this, ex.Message, "Greška pri učitavanju", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void EditEntitet_Click(object sender, RoutedEventArgs e)
        {
            if (MainTabControl.SelectedItem == KnjigeTab)
                OtvoriKnjigu(izmena: true);
            else if (MainTabControl.SelectedItem == PosetiociTab)
                EditPosetilac_Click(sender, e);
            else if (MainTabControl.SelectedItem == AutoriTab)
                SaProveromPodataka(IzmeniAutora);
        }

        private void EditPosetilac_Click(object sender, RoutedEventArgs e)
        {
            if (MainTabControl.SelectedItem != PosetiociTab)
                return;

            if (PosetiociDataGrid.SelectedItem is not PosetilacDTO izabrani)
            {
                MessageBox.Show(this, "Izaberite posetioca u tabeli.", "Izmena posetioca");
                return;
            }

            var posetilac = _posetilacController.GetByBrojClanskeKarte(izabrani.BrojClanskeKarte);
            if (posetilac == null)
            {
                UcitajPosetioce();
                MessageBox.Show(this, "Posetilac više ne postoji.", "Izmena posetioca");
                return;
            }

            var prozor = new EditPosetilac(_posetilacController, posetilac) { Owner = this };
            if (prozor.ShowDialog() == true)
                UcitajPosetioce();
        }

        private void Add_Click(object sender, RoutedEventArgs e)
        {
            if (MainTabControl.SelectedItem == KnjigeTab)
            {
                OtvoriKnjigu(izmena: false);
            }
            else if (MainTabControl.SelectedItem == PosetiociTab)
            {
                var prozor = new AddPosetilac(_posetilacController) { Owner = this };
                if (prozor.ShowDialog() == true)
                {
                    UcitajPosetioce();
                }
            }
            else if (MainTabControl.SelectedItem == AutoriTab)
            {
                var prozor = new AddAutor(_autorController) { Owner = this };
                if (prozor.ShowDialog() == true)
                    UcitajAutore();
            }
        }
    }
}
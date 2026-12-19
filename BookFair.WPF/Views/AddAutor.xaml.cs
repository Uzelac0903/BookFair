using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using BookFair.WPF.DTO;
using BookFair.WPF.Controllers;
using System.IO;

namespace BookFair.WPF.Views
{
    /// <summary>
    /// Interaction logic for AddAutor.xaml
    /// </summary>
    public partial class AddAutor : Window
    {
        private readonly AutorController _controller;
        public AutorDTO Autor { get; } = new();

        private readonly bool _izmena;

        public AddAutor(AutorController controller, BookFair.Core.Models.Autor? original = null)
        {
            _controller = controller;
            InitializeComponent();
            _izmena = original != null;
            if (original != null)
            {
                Autor = new AutorDTO(original);
                Title = "Izmena autora";
                BrojKarte.IsReadOnly = true;
            }

            // Validacija radi odmah, ali prvo sačekaj da korisnik uđe u polje.
            foreach (Control polje in ((Grid)Content).Children.OfType<Control>())
            {
                if (polje is not (TextBox or DatePicker))
                    continue;

                polje.SetValue(Validation.ErrorTemplateProperty, null);
                polje.GotKeyboardFocus += PrviFokus;
            }
            DataContext = this;
        }

        private void PrviFokus(object sender, KeyboardFocusChangedEventArgs e)
        {
            var polje = (Control)sender;
            polje.GotKeyboardFocus -= PrviFokus;
            polje.ClearValue(Validation.ErrorTemplateProperty);
            polje.SetBinding(ToolTipProperty,
                new Binding
                {
                    Source = polje,
                    Path = new PropertyPath("(0)/ErrorContent", Validation.ErrorsProperty)
                });
        }

        private void Potvrdi_Click(object sender, RoutedEventArgs e)
        {
            if (!Autor.IsValid)
                return;

            try
            {
                if (_izmena)
                {
                    if (!_controller.Update(Autor.ToAutor()))
                    {
                        MessageBox.Show(this, "Autor više nije dostupan ili su podaci neispravni.", Title);
                        return;
                    }
                }
                else if (!_controller.Add(Autor.ToAutor()))
                {
                    MessageBox.Show(this, "Autor sa tim brojem lične karte već postoji.",
                        Title, MessageBoxButton.OK, MessageBoxImage.Warning);
                    BrojKarte.Focus();
                    BrojKarte.SelectAll();
                    return;
                }
                DialogResult = true;
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException
                or FormatException or IndexOutOfRangeException or OverflowException)
            {
                MessageBox.Show(this, $"Proverite datoteku sa autorima. {ex.Message}",
                    "Čuvanje nije uspelo", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}

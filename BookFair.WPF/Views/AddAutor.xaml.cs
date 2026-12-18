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

namespace BookFair.WPF.Views
{
    /// <summary>
    /// Interaction logic for AddAutor.xaml
    /// </summary>
    public partial class AddAutor : Window
    {
        public AutorDTO Autor { get; set; }

        public AddAutor()
        {
            InitializeComponent();

            Autor = new AutorDTO();
            DataContext = this;
        }
    }
}

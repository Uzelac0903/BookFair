using System.Windows;
using BookFair.Core.Models;
using BookFair.WPF.Controllers;

namespace BookFair.WPF.Views;

public partial class EditPosetilac : Window
{
    public EditPosetilac(PosetilacController controller, Posetilac posetilac)
    {
        InitializeComponent();
        MaxHeight = SystemParameters.WorkArea.Height;
        Forma.Postavi(controller, posetilac);
    }
}

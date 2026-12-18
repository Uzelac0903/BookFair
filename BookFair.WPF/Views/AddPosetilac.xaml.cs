using System.Windows;
using BookFair.WPF.Controllers;

namespace BookFair.WPF.Views;

public partial class AddPosetilac : Window
{
    public AddPosetilac(PosetilacController controller)
    {
        InitializeComponent();
        MaxHeight = SystemParameters.WorkArea.Height;
        Forma.Postavi(controller);
    }
}

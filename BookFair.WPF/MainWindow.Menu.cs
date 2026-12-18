using System.Windows;

namespace BookFair.WPF;

public partial class MainWindow
{
    private void OpenPosetioci_Click(object sender, RoutedEventArgs e)
        => MainTabControl.SelectedItem = PosetiociTab;

    private void OpenKnjige_Click(object sender, RoutedEventArgs e)
        => MainTabControl.SelectedItem = KnjigeTab;

    private void OpenAutori_Click(object sender, RoutedEventArgs e)
        => MainTabControl.SelectedItem = AutoriTab;

    private void CloseWindow_Click(object sender, RoutedEventArgs e)
        => Close();

    private void About_Click(object sender, RoutedEventArgs e)
    {
        var version = typeof(MainWindow).Assembly.GetName().Version?.ToString(3);
        MessageBox.Show(this,
            $"BookFair {version}\n\n" +
            "Aplikacija za upravljanje posetiocima, autorima, knjigama i kupovinama na sajmu knjiga.\n\n" +
            "Aleksandar Uzelac – student FTN-a u Novom Sadu. Radi na evidenciji posetilaca, kupovina i izdavača.\n\n" +
            "Andjelija Djoric – studentkinja FTN-a u Novom Sadu. Radi na evidenciji autora, knjiga i adresa.",
            "O aplikaciji", MessageBoxButton.OK, MessageBoxImage.Information);
    }
}

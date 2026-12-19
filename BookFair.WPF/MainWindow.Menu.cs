using System.Windows;
using System.Windows.Input;
using BookFair.Core.Services;
using BookFair.Core.Utils;

namespace BookFair.WPF;

public partial class MainWindow
{
    private void OpenPosetioci_Click(object sender, RoutedEventArgs e)
        => MainTabControl.SelectedItem = PosetiociTab;

    private void OpenKnjige_Click(object sender, RoutedEventArgs e)
        => MainTabControl.SelectedItem = KnjigeTab;

    private void OpenAutori_Click(object sender, RoutedEventArgs e)
        => MainTabControl.SelectedItem = AutoriTab;

    private void OpenIzdavaci_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            var prozor = new Views.IzdavaciProzor(new Controllers.IzdavacController()) { Owner = this };
            prozor.ShowDialog();
        }
        catch (Exception ex) when (ex is System.IO.IOException or UnauthorizedAccessException or IndexOutOfRangeException)
        {
            MessageBox.Show(this, ex.Message, "Učitavanje izdavača nije uspelo",
                MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private void Save_Executed(object sender, ExecutedRoutedEventArgs e)
    {
        SaProveromPodataka(() =>
        {
            int broj = SaveService.FlushCsvFiles(DataPath.GetDataDirectory());
            string poruka = broj == 0
                ? "Još nema CSV datoteka za čuvanje."
                : $"Sve potvrđene izmene su sačuvane. Broj CSV datoteka: {broj}.";
            MessageBox.Show(this, poruka, "Čuvanje", MessageBoxButton.OK, MessageBoxImage.Information);
        });
    }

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

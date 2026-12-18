using System.Windows;
using System.Windows.Threading;

namespace BookFair.WPF;

public partial class MainWindow
{
    private readonly DispatcherTimer _statusTimer = new()
    {
        Interval = TimeSpan.FromSeconds(1)
    };

    private void StatusClock_Loaded(object sender, RoutedEventArgs e)
    {
        UpdateStatusClock();
        _statusTimer.Tick += StatusTimer_Tick;
        _statusTimer.Start();
    }

    private void StatusClock_Unloaded(object sender, RoutedEventArgs e)
    {
        _statusTimer.Stop();
        _statusTimer.Tick -= StatusTimer_Tick;
    }

    private void StatusTimer_Tick(object? sender, EventArgs e)
    {
        UpdateStatusClock();
    }

    private void UpdateStatusClock()
    {
        StatusClock.Text = DateTime.Now.ToString("dd.MM.yyyy.   HH:mm:ss");
    }
}

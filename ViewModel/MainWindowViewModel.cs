using System.Windows;
using WpfApp.Helper;
using WpfApp.View;

namespace WpfApp.ViewModel;

public class MainWindowViewModel
{
    public RelayCommand OpenEmployee { get; } = DatabaseCommand.Create(() => new WindowEmployee().ShowDialog());
    public RelayCommand OpenRole { get; } = DatabaseCommand.Create(() => new WindowRole().ShowDialog());
    public RelayCommand ExitApp { get; } = new RelayCommand(_ => Application.Current.Shutdown());
}

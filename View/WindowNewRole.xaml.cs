using System.Windows;
using WpfApp.Model;

namespace WpfApp.View;

public partial class WindowNewRole : Window
{
    public WindowNewRole() => InitializeComponent();

    private void BtnSave_Click(object sender, RoutedEventArgs e)
    {
        var role = (Role)DataContext;
        if (string.IsNullOrWhiteSpace(role.NameRole))
        {
            MessageBox.Show("Введите название должности.");
            return;
        }
        role.NameRole = role.NameRole.Trim();
        DialogResult = true;
    }

    private void BtnCancel_Click(object sender, RoutedEventArgs e) => DialogResult = false;
}

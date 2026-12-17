using System.Data.Entity;
using System.Windows;
using WpfApp.Model;

namespace WpfApp.View;

public partial class WindowNewEmployee : Window
{
    public WindowNewEmployee()
    {
        InitializeComponent();
        using var context = new CompanyEntities();
        CbRole.ItemsSource = context.Roles.AsNoTracking().OrderBy(r => r.NameRole).ToList();
    }

    private void BtnSave_Click(object sender, RoutedEventArgs e)
    {
        var person = (Person)DataContext;
        if (string.IsNullOrWhiteSpace(person.FirstName) || string.IsNullOrWhiteSpace(person.LastName)
            || !ClBirthday.SelectedDate.HasValue || CbRole.SelectedItem == null)
        {
            MessageBox.Show("Введите имя, фамилию, дату рождения и выберите должность.");
            return;
        }
        person.FirstName = person.FirstName.Trim();
        person.LastName = person.LastName.Trim();
        DialogResult = true;
    }

    private void BtnCancel_Click(object sender, RoutedEventArgs e) => DialogResult = false;
}

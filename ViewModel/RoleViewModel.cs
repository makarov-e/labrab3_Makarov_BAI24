using System.Collections.ObjectModel;
using System.Data.Entity;
using System.Windows;
using WpfApp.Helper;
using WpfApp.Model;
using WpfApp.View;

namespace WpfApp.ViewModel;

public class RoleViewModel
{
    public ObservableCollection<Role> ListRole { get; } = new();
    public Role? SelectedRole { get; set; }
    public RelayCommand AddRole { get; }
    public RelayCommand EditRole { get; }
    public RelayCommand DeleteRole { get; }

    public RoleViewModel()
    {
        GetRoles();
        AddRole = DatabaseCommand.Create(Add);
        EditRole = DatabaseCommand.Create(Edit, () => SelectedRole != null);
        DeleteRole = DatabaseCommand.Create(Delete, () => SelectedRole != null);
    }

    private void GetRoles()
    {
        using var context = new CompanyEntities();
        var rows = context.Roles.AsNoTracking().OrderBy(r => r.NameRole).ThenBy(r => r.Id).ToList();
        ListRole.Clear();
        foreach (var role in rows) ListRole.Add(role);
    }

    private void Add()
    {
        var role = new Role();
        var form = new WindowNewRole { Title = "Новая должность", DataContext = role };
        if (form.ShowDialog() != true) return;
        using var context = new CompanyEntities();
        context.Roles.Add(role);
        context.SaveChanges();
        GetRoles();
    }

    private void Edit()
    {
        if (SelectedRole is not Role selected) return;
        // Форма изменяет копию. Отмена сохраняет исходное название в таблице и в БД.
        var draft = new Role { Id = selected.Id, NameRole = selected.NameRole };
        var form = new WindowNewRole { Title = "Редактирование должности", DataContext = draft };
        if (form.ShowDialog() != true) return;
        using var context = new CompanyEntities();
        var role = context.Roles.Find(draft.Id);
        if (role != null)
        {
            role.NameRole = draft.NameRole;
            context.SaveChanges();
        }
        GetRoles();
    }

    private void Delete()
    {
        if (SelectedRole is not Role selected) return;
        if (MessageBox.Show($"Удалить должность «{selected.NameRole}»?", "Предупреждение",
                MessageBoxButton.OKCancel, MessageBoxImage.Warning) != MessageBoxResult.OK) return;
        using var context = new CompanyEntities();
        if (context.Persons.Any(p => p.RoleId == selected.Id))
        {
            MessageBox.Show("Сначала назначьте другую должность сотрудникам, которые занимают эту должность.");
            return;
        }
        var role = context.Roles.Find(selected.Id);
        if (role != null)
        {
            context.Roles.Remove(role);
            context.SaveChanges();
        }
        GetRoles();
    }
}

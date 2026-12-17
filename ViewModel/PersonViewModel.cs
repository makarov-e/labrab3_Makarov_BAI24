using System.Collections.ObjectModel;
using System.Data.Entity;
using System.Windows;
using WpfApp.Helper;
using WpfApp.Model;
using WpfApp.View;

namespace WpfApp.ViewModel;

public class PersonViewModel
{
    public ObservableCollection<Person> ListPerson { get; } = new();
    public Person? SelectedPerson { get; set; }
    public RelayCommand AddPerson { get; }
    public RelayCommand EditPerson { get; }
    public RelayCommand DeletePerson { get; }

    public PersonViewModel()
    {
        GetPersons();
        AddPerson = DatabaseCommand.Create(Add);
        EditPerson = DatabaseCommand.Create(Edit, () => SelectedPerson != null);
        DeletePerson = DatabaseCommand.Create(Delete, () => SelectedPerson != null);
    }

    private void GetPersons()
    {
        using var context = new CompanyEntities();
        // Загружаем Role вместе с Person: таблица читает Role.NameRole даже после закрытия контекста.
        var rows = context.Persons.AsNoTracking().Include(p => p.Role)
            .OrderBy(p => p.LastName).ThenBy(p => p.FirstName).ThenBy(p => p.Id).ToList();
        ListPerson.Clear();
        foreach (var person in rows) ListPerson.Add(person);
    }

    private void Add()
    {
        var person = new Person { Birthday = DateTime.Today };
        var form = new WindowNewEmployee { Title = "Новый сотрудник", DataContext = person };
        if (form.ShowDialog() != true) return;
        using var context = new CompanyEntities();
        context.Persons.Add(person);
        context.SaveChanges();
        GetPersons();
    }

    private void Edit()
    {
        if (SelectedPerson is not Person selected) return;
        var draft = new Person { Id = selected.Id, RoleId = selected.RoleId, FirstName = selected.FirstName,
            LastName = selected.LastName, Birthday = selected.Birthday };
        var form = new WindowNewEmployee { Title = "Редактирование сотрудника", DataContext = draft };
        if (form.ShowDialog() != true) return;
        using var context = new CompanyEntities();
        var person = context.Persons.Find(draft.Id);
        if (person != null)
        {
            // EF отслеживает найденную сущность и при SaveChanges записывает изменённые поля.
            context.Entry(person).CurrentValues.SetValues(draft);
            context.SaveChanges();
        }
        GetPersons();
    }

    private void Delete()
    {
        if (SelectedPerson is not Person selected) return;
        if (MessageBox.Show($"Удалить сотрудника {selected.LastName} {selected.FirstName}?", "Предупреждение",
                MessageBoxButton.OKCancel, MessageBoxImage.Warning) != MessageBoxResult.OK) return;
        using var context = new CompanyEntities();
        var person = context.Persons.Find(selected.Id);
        if (person != null)
        {
            context.Persons.Remove(person);
            context.SaveChanges();
        }
        GetPersons();
    }
}

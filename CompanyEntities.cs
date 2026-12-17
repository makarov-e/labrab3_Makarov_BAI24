using System.Data.Entity;
using WpfApp.Model;

namespace WpfApp;

public class CompanyEntities : DbContext
{
    static CompanyEntities() => Database.SetInitializer(new CompanyInitializer());
    public CompanyEntities() : base("name=CompanyEntities") { }

    public virtual DbSet<Role> Roles { get; set; } = null!;
    public virtual DbSet<Person> Persons { get; set; } = null!;

    protected override void OnModelCreating(DbModelBuilder model)
    {
        model.Entity<Role>().ToTable("Roles").Property(r => r.NameRole).IsRequired();
        model.Entity<Person>().ToTable("People").Property(p => p.LastName).IsRequired();
        model.Entity<Person>().Property(p => p.FirstName).IsRequired();
        model.Entity<Person>().Property(p => p.Birthday).HasColumnType("date");
        model.Entity<Person>().HasRequired(p => p.Role).WithMany(r => r.Persons)
            .HasForeignKey(p => p.RoleId).WillCascadeOnDelete(false);
    }
}

// Seed вызывается при создании новой БД. Последующие запуски читают сохранённые данные.
internal class CompanyInitializer : CreateDatabaseIfNotExists<CompanyEntities>
{
    protected override void Seed(CompanyEntities context)
    {
        var director = new Role { NameRole = "Директор" };
        var accountant = new Role { NameRole = "Бухгалтер" };
        var manager = new Role { NameRole = "Менеджер" };
        context.Persons.AddRange(new[]
        {
            new Person { FirstName = "Иван", LastName = "Иванов", Birthday = new DateTime(1980, 2, 28), Role = director },
            new Person { FirstName = "Петр", LastName = "Петров", Birthday = new DateTime(1981, 3, 20), Role = accountant },
            new Person { FirstName = "Виктор", LastName = "Викторов", Birthday = new DateTime(1982, 4, 16), Role = manager },
            new Person { FirstName = "Сидор", LastName = "Сидоров", Birthday = new DateTime(1983, 5, 10), Role = manager }
        });
        context.SaveChanges();
    }
}

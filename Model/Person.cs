using System;

namespace WpfApp.Model;

public class Person
{
    public int Id { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public DateTime Birthday { get; set; }
    // RoleId хранится в таблице, а Role даёт доступ к связанной должности в C#.
    public int RoleId { get; set; }
    public virtual Role Role { get; set; } = null!;
}

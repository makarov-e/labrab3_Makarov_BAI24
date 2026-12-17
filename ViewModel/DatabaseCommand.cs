using System.Data.Common;
using System.Data.Entity.Core;
using System.Data.Entity.Infrastructure;
using System.Data.Entity.Validation;
using System.Windows;
using WpfApp.Helper;

namespace WpfApp.ViewModel;

internal static class DatabaseCommand
{
    // Ошибки чтения и сохранения показываются у той команды, которую вызвал пользователь.
    public static RelayCommand Create(Action action, Func<bool>? available = null) =>
        new RelayCommand(_ =>
        {
            try { action(); }
            catch (Exception ex) when (ex is DbException or EntityException or DbUpdateException
                or DbEntityValidationException or InvalidOperationException)
            {
                MessageBox.Show("Не удалось выполнить операцию с базой данных.\n" + ex.GetBaseException().Message,
                    "База данных", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }, _ => available?.Invoke() ?? true);
}

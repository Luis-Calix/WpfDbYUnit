using System.Windows;
using WpfMvvmDemo.Data;

namespace WpfMvvmDemo;

public partial class App : Application
{
    protected override async void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        // Crear y migrar la BD al iniciar la aplicación
        using var db = new AppDbContext();
        await db.Database.EnsureCreatedAsync();
    }
}

using AgendaContactos.Services;

namespace AgendaContactos;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();
        Application.Run(new FormAgregar(new AgendaService()));
    }
}

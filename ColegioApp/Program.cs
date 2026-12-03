using ColegioApp.Infraestructura;
using ColegioApp.Presentacion;

namespace ColegioApp;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();

        var servicios = new ContenedorDeServicios();
        DatosDemo.Cargar(servicios);

        Application.Run(new MainForm(servicios));
    }
}

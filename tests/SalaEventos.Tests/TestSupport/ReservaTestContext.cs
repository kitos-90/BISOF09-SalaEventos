using SalaEventos;

namespace SalaEventos.Tests.TestSupport;

public sealed class ReservaTestContext : IDisposable
{
    private readonly string directorioOriginal = Directory.GetCurrentDirectory();
    private readonly string directorioTemporal = Path.Combine(
        Path.GetTempPath(),
        "SalaEventos.Tests",
        Guid.NewGuid().ToString("N"));

    public GestorReservas Gestor { get; }

    public ReservaTestContext()
    {
        Directory.CreateDirectory(directorioTemporal);
        Directory.SetCurrentDirectory(directorioTemporal);

        GestorReservas.Clientes.Clear();
        GestorReservas.Salas.Clear();
        GestorReservas.Reservas.Clear();
        GestorReservas.SiguienteId = 1;

        Gestor = new GestorReservas();
        Gestor.CargarDatosIniciales();
    }

    public void Dispose()
    {
        Directory.SetCurrentDirectory(directorioOriginal);
        Directory.Delete(directorioTemporal, recursive: true);
    }
}

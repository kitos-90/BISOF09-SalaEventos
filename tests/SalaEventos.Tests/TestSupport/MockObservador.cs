using SalaEventos;

namespace SalaEventos.Tests.TestSupport;

public sealed class MockObservador : IObservadorDeReservas
{
    public List<Reserva> ReservasRecibidas { get; } = new List<Reserva>();

    public void Actualizar(Reserva reserva)
    {
        ReservasRecibidas.Add(reserva);
    }
}

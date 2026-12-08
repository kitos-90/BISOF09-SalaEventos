using SalaEventos.Tests.TestSupport;

namespace SalaEventos.Tests.PruebasGrupo4;

public class ObserverTests
{
    [Fact]
    public void CrearReserva_ReservaValida_NotificaUnaVez()
    {
        // Arrange
        using ReservaTestContext contexto = new ReservaTestContext();
        MockObservador observador = new MockObservador();
        contexto.Gestor.Suscribir(observador);
        DateTime fecha = DateTime.Today.AddDays(1);

        // Act
        contexto.Gestor.CrearReserva(1, 1, fecha, 9, 2, false, false, "TEXTO");

        // Assert
        Assert.Single(observador.ReservasRecibidas);
    }

    [Fact]
    public void CrearReserva_ValidacionFallida_NoNotifica()
    {
        // Arrange
        using ReservaTestContext contexto = new ReservaTestContext();
        MockObservador observador = new MockObservador();
        contexto.Gestor.Suscribir(observador);
        DateTime fecha = DateTime.Today.AddDays(1);

        // Act
        string resultado = contexto.Gestor.CrearReserva(1, 1, fecha, 9, 13, false, false, "TEXTO");

        // Assert
        Assert.Equal(("ERROR: las horas deben estar entre 1 y 12", 0),
            (resultado, observador.ReservasRecibidas.Count));
    }

    [Fact]
    public void CrearReserva_DosObservadores_NotificaUnaVezACadaUno()
    {
        // Arrange
        using ReservaTestContext contexto = new ReservaTestContext();
        MockObservador primerObservador = new MockObservador();
        MockObservador segundoObservador = new MockObservador();
        contexto.Gestor.Suscribir(primerObservador);
        contexto.Gestor.Suscribir(segundoObservador);
        DateTime fecha = DateTime.Today.AddDays(1);

        // Act
        contexto.Gestor.CrearReserva(1, 1, fecha, 9, 2, false, false, "TEXTO");

        // Assert
        Assert.Equal((1, 1),
            (primerObservador.ReservasRecibidas.Count, segundoObservador.ReservasRecibidas.Count));
    }
}

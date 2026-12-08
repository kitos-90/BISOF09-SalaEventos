using SalaEventos.Tests.TestSupport;

namespace SalaEventos.Tests.PruebasGrupo4;

public class ReservaValidationTests
{
    [Fact]
    public void CrearReserva_HoraDeInicio21_DevuelveErrorDeHorario()
    {
        // Arrange
        using ReservaTestContext contexto = new ReservaTestContext();
        DateTime fecha = DateTime.Today.AddDays(1);

        // Act
        string resultado = contexto.Gestor.CrearReserva(1, 1, fecha, 21, 1, false, false, "TEXTO");

        // Assert
        Assert.Equal("ERROR: hora de inicio fuera del horario", resultado);
    }

    [Fact]
    public void CrearReserva_SalaInexistente_DevuelveErrorDeSala()
    {
        // Arrange
        using ReservaTestContext contexto = new ReservaTestContext();
        DateTime fecha = DateTime.Today.AddDays(1);

        // Act
        string resultado = contexto.Gestor.CrearReserva(1, 999, fecha, 9, 1, false, false, "TEXTO");

        // Assert
        Assert.Equal("ERROR: la sala no existe", resultado);
    }
}

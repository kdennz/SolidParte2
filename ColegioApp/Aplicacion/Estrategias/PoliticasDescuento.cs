using ColegioApp.Dominio.Contratos;
using ColegioApp.Dominio.Entidades;

namespace ColegioApp.Aplicacion.Estrategias;

/// <summary>5% en mensualidades pagadas con 5 días o más de anticipación.</summary>
public sealed class DescuentoPagoAnticipado : IPoliticaDescuento
{
    public string Nombre => "Pago anticipado (5%)";

    public decimal Calcular(Pago pago, DateTime fechaPago)
    {
        bool aplica = pago.Concepto == ConceptoPago.Mensualidad
                      && fechaPago.Date <= pago.FechaVencimiento.Date.AddDays(-5);
        return aplica ? Math.Round(pago.MontoBase * 0.05m, 2) : 0m;
    }
}

/// <summary>10% en mensualidades si el estudiante tiene hermanos (comparten padre/tutor) en el colegio.</summary>
public sealed class DescuentoPorHermanos : IPoliticaDescuento
{
    private readonly IReadRepository<Estudiante> _estudiantes;

    public DescuentoPorHermanos(IReadRepository<Estudiante> estudiantes)
    {
        _estudiantes = estudiantes;
    }

    public string Nombre => "Hermanos (10%)";

    public decimal Calcular(Pago pago, DateTime fechaPago)
    {
        if (pago.Concepto != ConceptoPago.Mensualidad) return 0m;

        Estudiante? estudiante = _estudiantes.ObtenerPorId(pago.EstudianteId);
        if (estudiante is null) return 0m;

        bool tieneHermanos = _estudiantes.ObtenerTodos()
            .Any(e => e.Id != estudiante.Id && e.PadresIds.Intersect(estudiante.PadresIds).Any());

        return tieneHermanos ? Math.Round(pago.MontoBase * 0.10m, 2) : 0m;
    }
}

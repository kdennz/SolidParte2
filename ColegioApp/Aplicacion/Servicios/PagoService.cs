using ColegioApp.Dominio;
using ColegioApp.Dominio.Contratos;
using ColegioApp.Dominio.Entidades;

namespace ColegioApp.Aplicacion.Servicios;

public sealed class PagoService : IPagoService
{
    private readonly IRepository<Pago> _pagos;
    private readonly IReadRepository<Estudiante> _estudiantes;
    private readonly IReadOnlyList<IMetodoPago> _metodos;
    private readonly IReadOnlyList<IPoliticaDescuento> _politicas;

    public PagoService(
        IRepository<Pago> pagos,
        IReadRepository<Estudiante> estudiantes,
        IEnumerable<IMetodoPago> metodos,
        IEnumerable<IPoliticaDescuento> politicas)
    {
        _pagos = pagos;
        _estudiantes = estudiantes;
        _metodos = metodos.ToList();
        _politicas = politicas.ToList();
    }

    public Resultado Generar(Guid estudianteId, ConceptoPago concepto, decimal monto, DateTime vencimiento)
    {
        if (_estudiantes.ObtenerPorId(estudianteId) is null)
            return Resultado.Error("Seleccione un estudiante.");

        try
        {
            _pagos.Agregar(new Pago(estudianteId, concepto, monto, vencimiento.Date));
            return Resultado.Ok("Cobro generado.");
        }
        catch (ArgumentException ex)
        {
            return Resultado.Error(ex.Message);
        }
    }

    public Resultado Cobrar(Guid pagoId, MetodoPago metodo, DateTime fechaPago)
    {
        Pago? pago = _pagos.ObtenerPorId(pagoId);
        if (pago is null) return Resultado.Error("Seleccione un pago.");
        if (pago.Estado == EstadoPago.Pagado) return Resultado.Error("Ese pago ya fue realizado.");

        IMetodoPago? estrategia = _metodos.FirstOrDefault(m => m.Tipo == metodo);
        if (estrategia is null) return Resultado.Error($"El método {metodo} no está disponible.");

        decimal descuento = _politicas.Sum(p => p.Calcular(pago, fechaPago));
        descuento = Math.Min(descuento, pago.MontoBase);

        pago.AplicarDescuento(descuento);
        pago.AplicarRecargo(estrategia.CalcularRecargo(pago.MontoNeto));
        estrategia.Procesar(pago, fechaPago);

        return Resultado.Ok($"Pago registrado con {metodo}. Descuento: {pago.Descuento:N2}, recargo: {pago.Recargo:N2}, total cobrado: {pago.MontoFinal:N2}.");
    }

    public IReadOnlyList<Pago> ObtenerTodos() => _pagos.ObtenerTodos();
}

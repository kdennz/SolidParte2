namespace ColegioApp.Dominio.Entidades;

public enum ConceptoPago
{
    Matricula,
    Mensualidad,
    Material,
    Otro
}

public enum MetodoPago
{
    Efectivo,
    Tarjeta,
    Transferencia
}

public enum EstadoPago
{
    Pendiente,
    Pagado
}

public class Pago : Entidad
{
    public Pago(Guid estudianteId, ConceptoPago concepto, decimal montoBase, DateTime fechaVencimiento)
    {
        if (montoBase <= 0) throw new ArgumentException("El monto debe ser mayor que cero.");
        EstudianteId = estudianteId;
        Concepto = concepto;
        MontoBase = montoBase;
        FechaVencimiento = fechaVencimiento;
        Estado = EstadoPago.Pendiente;
    }

    public Guid EstudianteId { get; }
    public ConceptoPago Concepto { get; }
    public decimal MontoBase { get; }
    public DateTime FechaVencimiento { get; }
    public decimal Descuento { get; private set; }
    public decimal Recargo { get; private set; }
    public EstadoPago Estado { get; private set; }
    public MetodoPago? Metodo { get; private set; }
    public DateTime? FechaPago { get; private set; }

    public decimal MontoNeto => MontoBase - Descuento;
    public decimal MontoFinal => MontoNeto + Recargo;

    public void AplicarDescuento(decimal descuento)
    {
        AsegurarPendiente();
        if (descuento < 0 || descuento > MontoBase) throw new ArgumentOutOfRangeException(nameof(descuento));
        Descuento = descuento;
    }

    public void AplicarRecargo(decimal recargo)
    {
        AsegurarPendiente();
        if (recargo < 0) throw new ArgumentOutOfRangeException(nameof(recargo));
        Recargo = recargo;
    }

    public void MarcarPagado(MetodoPago metodo, DateTime fecha)
    {
        AsegurarPendiente();
        Metodo = metodo;
        FechaPago = fecha;
        Estado = EstadoPago.Pagado;
    }

    private void AsegurarPendiente()
    {
        if (Estado == EstadoPago.Pagado) throw new InvalidOperationException("El pago ya fue realizado.");
    }
}

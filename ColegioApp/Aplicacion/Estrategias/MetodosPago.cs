using ColegioApp.Dominio.Contratos;
using ColegioApp.Dominio.Entidades;

namespace ColegioApp.Aplicacion.Estrategias;

public sealed class PagoEfectivo : IMetodoPago
{
    public MetodoPago Tipo => MetodoPago.Efectivo;
    public decimal CalcularRecargo(decimal montoNeto) => 0m;
    public void Procesar(Pago pago, DateTime fecha) => pago.MarcarPagado(Tipo, fecha);
}

public sealed class PagoTransferencia : IMetodoPago
{
    public MetodoPago Tipo => MetodoPago.Transferencia;
    public decimal CalcularRecargo(decimal montoNeto) => 0m;
    public void Procesar(Pago pago, DateTime fecha) => pago.MarcarPagado(Tipo, fecha);
}

public sealed class PagoTarjeta : IMetodoPago
{
    private const decimal PorcentajeRecargo = 0.025m;

    public MetodoPago Tipo => MetodoPago.Tarjeta;
    public decimal CalcularRecargo(decimal montoNeto) => Math.Round(montoNeto * PorcentajeRecargo, 2);
    public void Procesar(Pago pago, DateTime fecha) => pago.MarcarPagado(Tipo, fecha);
}

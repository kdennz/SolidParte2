using ColegioApp.Dominio.Contratos;
using ColegioApp.Dominio.Entidades;

namespace ColegioApp.Presentacion;

public sealed class PagosControl : UserControl, IRefrescable
{
    private readonly IPagoService _pagos;
    private readonly IReadRepository<Estudiante> _estudiantes;

    private readonly ComboBox _estudiante = Ui.Combo(240);
    private readonly ComboBox _concepto = Ui.Combo(120);
    private readonly NumericUpDown _monto = Ui.Numero(1, 1000000, 3000, 2, 110);
    private readonly DateTimePicker _vencimiento = Ui.Fecha(DateTime.Today.AddDays(10));
    private readonly ComboBox _metodo = Ui.Combo(130);
    private readonly DateTimePicker _fechaPago = Ui.Fecha(DateTime.Today);
    private readonly DataGridView _grid = Ui.CrearGrid();

    public PagosControl(IPagoService pagos, IReadRepository<Estudiante> estudiantes)
    {
        _pagos = pagos;
        _estudiantes = estudiantes;

        Dock = DockStyle.Fill;

        _concepto.DataSource = Enum.GetValues(typeof(ConceptoPago));
        _metodo.DataSource = Enum.GetValues(typeof(MetodoPago));

        Button btnGenerar = Ui.Boton("Generar cobro");
        btnGenerar.Click += (_, _) => Generar();

        Button btnCobrar = Ui.Boton("Cobrar pago seleccionado");
        btnCobrar.Click += (_, _) => Cobrar();

        var fila1 = Ui.Fila(
            Ui.Etiqueta("Estudiante:"), _estudiante,
            Ui.Etiqueta("Concepto:"), _concepto,
            Ui.Etiqueta("Monto:"), _monto,
            Ui.Etiqueta("Vence:"), _vencimiento,
            btnGenerar);

        var fila2 = Ui.Fila(
            Ui.Etiqueta("Método de pago:"), _metodo,
            Ui.Etiqueta("Fecha de pago:"), _fechaPago,
            btnCobrar);

        Controls.Add(Ui.Apilar(fila1, fila2, _grid));
    }

    private void Generar()
    {
        var concepto = (ConceptoPago)_concepto.SelectedItem!;
        Ui.Mostrar(_pagos.Generar(Ui.IdSeleccionado(_estudiante), concepto, _monto.Value, _vencimiento.Value));
        Refrescar();
    }

    private void Cobrar()
    {
        if (_grid.CurrentRow?.Cells["Id"].Value is not Guid pagoId)
        {
            Ui.Error("Seleccione un pago de la tabla.");
            return;
        }

        var metodo = (MetodoPago)_metodo.SelectedItem!;
        Ui.Mostrar(_pagos.Cobrar(pagoId, metodo, _fechaPago.Value.Date));
        Refrescar();
    }

    public void Refrescar()
    {
        Ui.Llenar(_estudiante, _estudiantes.ObtenerTodos()
            .Select(e => new Opcion($"{e.NombreCompleto} ({e.Matricula})", e.Id)));

        _grid.DataSource = _pagos.ObtenerTodos()
            .OrderBy(p => p.Estado)
            .ThenBy(p => p.FechaVencimiento)
            .Select(p => new
            {
                p.Id,
                Estudiante = _estudiantes.ObtenerPorId(p.EstudianteId)?.NombreCompleto ?? "?",
                Concepto = p.Concepto.ToString(),
                Base = p.MontoBase.ToString("N2"),
                Descuento = p.Descuento.ToString("N2"),
                Recargo = p.Recargo.ToString("N2"),
                Total = p.MontoFinal.ToString("N2"),
                Vence = p.FechaVencimiento.ToString("dd/MM/yyyy"),
                Estado = p.Estado.ToString(),
                Metodo = p.Metodo?.ToString() ?? "-"
            })
            .ToList();

        Ui.OcultarColumna(_grid, "Id");
    }
}

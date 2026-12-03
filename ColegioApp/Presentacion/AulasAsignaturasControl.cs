using ColegioApp.Dominio.Contratos;
using ColegioApp.Dominio.Entidades;

namespace ColegioApp.Presentacion;

public sealed class AulasAsignaturasControl : UserControl, IRefrescable
{
    private readonly IRepository<Aula> _aulas;
    private readonly IRepository<Asignatura> _asignaturas;

    private readonly TextBox _aulaNombre = Ui.Texto(140);
    private readonly NumericUpDown _aulaCapacidad = Ui.Numero(1, 500, 30);
    private readonly ComboBox _aulaTipo = Ui.Combo(130);
    private readonly TextBox _asigCodigo = Ui.Texto(80);
    private readonly TextBox _asigNombre = Ui.Texto(180);
    private readonly NumericUpDown _asigCreditos = Ui.Numero(1, 20, 3);
    private readonly NumericUpDown _asigHoras = Ui.Numero(1, 40, 4);
    private readonly DataGridView _gridAulas = Ui.CrearGrid();
    private readonly DataGridView _gridAsignaturas = Ui.CrearGrid();

    public AulasAsignaturasControl(IRepository<Aula> aulas, IRepository<Asignatura> asignaturas)
    {
        _aulas = aulas;
        _asignaturas = asignaturas;

        Dock = DockStyle.Fill;
        _aulaTipo.DataSource = Enum.GetValues(typeof(TipoAula));

        Button btnAula = Ui.Boton("Agregar aula");
        btnAula.Click += (_, _) => AgregarAula();

        Button btnAsignatura = Ui.Boton("Agregar asignatura");
        btnAsignatura.Click += (_, _) => AgregarAsignatura();

        var filaAula = Ui.Fila(
            Ui.Etiqueta("Aula:"), _aulaNombre,
            Ui.Etiqueta("Capacidad:"), _aulaCapacidad,
            Ui.Etiqueta("Tipo:"), _aulaTipo,
            btnAula);

        var filaAsignatura = Ui.Fila(
            Ui.Etiqueta("Código:"), _asigCodigo,
            Ui.Etiqueta("Nombre:"), _asigNombre,
            Ui.Etiqueta("Créditos:"), _asigCreditos,
            Ui.Etiqueta("Horas/semana:"), _asigHoras,
            btnAsignatura);

        Controls.Add(Ui.Apilar(filaAula, _gridAulas, filaAsignatura, _gridAsignaturas));
    }

    private void AgregarAula()
    {
        try
        {
            var tipo = (TipoAula)_aulaTipo.SelectedItem!;
            _aulas.Agregar(new Aula(_aulaNombre.Text, (int)_aulaCapacidad.Value, tipo));
            _aulaNombre.Clear();
            Refrescar();
        }
        catch (ArgumentException ex)
        {
            Ui.Error(ex.Message);
        }
    }

    private void AgregarAsignatura()
    {
        try
        {
            _asignaturas.Agregar(new Asignatura(_asigCodigo.Text, _asigNombre.Text, (int)_asigCreditos.Value, (int)_asigHoras.Value));
            _asigCodigo.Clear();
            _asigNombre.Clear();
            Refrescar();
        }
        catch (ArgumentException ex)
        {
            Ui.Error(ex.Message);
        }
    }

    public void Refrescar()
    {
        _gridAulas.DataSource = _aulas.ObtenerTodos()
            .Select(a => new { a.Nombre, a.Capacidad, Tipo = a.Tipo.ToString() })
            .ToList();

        _gridAsignaturas.DataSource = _asignaturas.ObtenerTodos()
            .Select(a => new { a.Codigo, a.Nombre, a.Creditos, HorasSemanales = a.HorasSemanales })
            .ToList();
    }
}

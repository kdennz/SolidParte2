using ColegioApp.Dominio.Contratos;
using ColegioApp.Dominio.Entidades;

namespace ColegioApp.Presentacion;

public sealed class CalificacionesControl : UserControl, IRefrescable
{
    private readonly ICalificacionService _calificaciones;
    private readonly IInscripcionService _inscripciones;
    private readonly IReadRepository<Curso> _cursos;
    private readonly IReadRepository<Estudiante> _estudiantes;
    private readonly IReadRepository<Asignatura> _asignaturas;

    private readonly ComboBox _curso = Ui.Combo(150);
    private readonly ComboBox _estudiante = Ui.Combo(230);
    private readonly ComboBox _asignatura = Ui.Combo(190);
    private readonly NumericUpDown _periodo = Ui.Numero(1, 4, 1, 0, 55);
    private readonly TextBox _descripcion = Ui.Texto(170);
    private readonly NumericUpDown _valor = Ui.Numero(0, 100, 80, 1, 75);
    private readonly NumericUpDown _peso = Ui.Numero(0.5m, 10, 1, 1, 65);
    private readonly Label _lblCalculo = Ui.Etiqueta("");
    private readonly DataGridView _gridNotas = Ui.CrearGrid();
    private readonly DataGridView _gridBoletin = Ui.CrearGrid();

    public CalificacionesControl(
        ICalificacionService calificaciones,
        IInscripcionService inscripciones,
        IReadRepository<Curso> cursos,
        IReadRepository<Estudiante> estudiantes,
        IReadRepository<Asignatura> asignaturas)
    {
        _calificaciones = calificaciones;
        _inscripciones = inscripciones;
        _cursos = cursos;
        _estudiantes = estudiantes;
        _asignaturas = asignaturas;

        Dock = DockStyle.Fill;

        _curso.SelectedIndexChanged += (_, _) => CargarDependientes();
        _estudiante.SelectedIndexChanged += (_, _) => RefrescarGrids();

        Button btnRegistrar = Ui.Boton("Registrar nota");
        btnRegistrar.Click += (_, _) => Registrar();

        var fila1 = Ui.Fila(
            Ui.Etiqueta("Curso:"), _curso,
            Ui.Etiqueta("Estudiante:"), _estudiante,
            Ui.Etiqueta("Asignatura:"), _asignatura);

        var fila2 = Ui.Fila(
            Ui.Etiqueta("Periodo:"), _periodo,
            Ui.Etiqueta("Evaluación:"), _descripcion,
            Ui.Etiqueta("Nota (0-100):"), _valor,
            Ui.Etiqueta("Peso:"), _peso,
            btnRegistrar);

        var fila3 = Ui.Fila(_lblCalculo);

        Controls.Add(Ui.Apilar(fila1, fila2, fila3, _gridNotas, _gridBoletin));
    }

    private void Registrar()
    {
        Guid estudianteId = Ui.IdSeleccionado(_estudiante);
        Guid cursoId = Ui.IdSeleccionado(_curso);
        Guid asignaturaId = Ui.IdSeleccionado(_asignatura);

        if (estudianteId == Guid.Empty || cursoId == Guid.Empty || asignaturaId == Guid.Empty)
        {
            Ui.Error("Seleccione curso, estudiante y asignatura.");
            return;
        }

        try
        {
            var nota = new Calificacion(estudianteId, cursoId, asignaturaId, (int)_periodo.Value, _descripcion.Text, _valor.Value, _peso.Value);
            Ui.Mostrar(_calificaciones.Registrar(nota));
            _descripcion.Clear();
        }
        catch (ArgumentException ex)
        {
            Ui.Error(ex.Message);
        }

        RefrescarGrids();
    }

    /// <summary>Estudiantes inscritos en el curso y asignaturas del curso (o todas si no tiene).</summary>
    private void CargarDependientes()
    {
        Guid cursoId = Ui.IdSeleccionado(_curso);
        Curso? curso = _cursos.ObtenerPorId(cursoId);

        List<Opcion> estudiantes = new List<Opcion>();
        foreach (Inscripcion inscripcion in _inscripciones.ObtenerPorCurso(cursoId))
        {
            Estudiante? e = _estudiantes.ObtenerPorId(inscripcion.EstudianteId);
            if (e != null) estudiantes.Add(new Opcion($"{e.NombreCompleto} ({e.Matricula})", e.Id));
        }
        Ui.Llenar(_estudiante, estudiantes);

        IEnumerable<Asignatura> origen = _asignaturas.ObtenerTodos();
        if (curso != null && curso.AsignaturasIds.Count > 0)
            origen = origen.Where(a => curso.AsignaturasIds.Contains(a.Id));
        Ui.Llenar(_asignatura, origen.Select(a => new Opcion(a.Nombre, a.Id)));

        RefrescarGrids();
    }

    private string NombreAsignatura(Guid id) => _asignaturas.ObtenerPorId(id)?.Nombre ?? "?";

    private void RefrescarGrids()
    {
        Guid cursoId = Ui.IdSeleccionado(_curso);
        Guid estudianteId = Ui.IdSeleccionado(_estudiante);

        _lblCalculo.Text = $"Cálculo de la nota final: {_calificaciones.NombreCalculadora}. Aprueba con 70 o más.";

        _gridNotas.DataSource = _calificaciones.ObtenerNotas(estudianteId, cursoId)
            .Select(n => new
            {
                n.Periodo,
                Asignatura = NombreAsignatura(n.AsignaturaId),
                Evaluacion = n.Descripcion,
                Nota = n.Valor.ToString("N1"),
                Peso = n.Peso.ToString("N1")
            })
            .ToList();

        _gridBoletin.DataSource = _calificaciones.GenerarBoletin(estudianteId, cursoId)
            .Select(l => new
            {
                Asignatura = NombreAsignatura(l.AsignaturaId),
                PromedioFinal = l.Promedio.ToString("N2"),
                Literal = l.Literal,
                Estado = l.Aprobado ? "Aprobado" : "Reprobado"
            })
            .ToList();
    }

    public void Refrescar()
    {
        Ui.Llenar(_curso, _cursos.ObtenerTodos().Select(c => new Opcion(c.Nombre, c.Id)));
        CargarDependientes();
    }
}

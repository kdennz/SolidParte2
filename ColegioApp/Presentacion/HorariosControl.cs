using ColegioApp.Dominio.Contratos;
using ColegioApp.Dominio.Entidades;

namespace ColegioApp.Presentacion;

public sealed class HorariosControl : UserControl, IRefrescable
{
    private static readonly DayOfWeek[] DiasLectivos =
    {
        DayOfWeek.Monday, DayOfWeek.Tuesday, DayOfWeek.Wednesday, DayOfWeek.Thursday, DayOfWeek.Friday
    };

    private readonly IHorarioService _horarios;
    private readonly IReadRepository<Curso> _cursos;
    private readonly IReadRepository<Asignatura> _asignaturas;
    private readonly IReadRepository<Profesor> _profesores;
    private readonly IReadRepository<Aula> _aulas;

    private readonly ComboBox _curso = Ui.Combo(150);
    private readonly ComboBox _asignatura = Ui.Combo(190);
    private readonly ComboBox _profesor = Ui.Combo(190);
    private readonly ComboBox _aula = Ui.Combo(190);
    private readonly ComboBox _dia = Ui.Combo(110);
    private readonly DateTimePicker _inicio = Ui.Hora(8);
    private readonly DateTimePicker _fin = Ui.Hora(9);
    private readonly DataGridView _grid = Ui.CrearGrid();

    public HorariosControl(
        IHorarioService horarios,
        IReadRepository<Curso> cursos,
        IReadRepository<Asignatura> asignaturas,
        IReadRepository<Profesor> profesores,
        IReadRepository<Aula> aulas)
    {
        _horarios = horarios;
        _cursos = cursos;
        _asignaturas = asignaturas;
        _profesores = profesores;
        _aulas = aulas;

        Dock = DockStyle.Fill;

        foreach (DayOfWeek dia in DiasLectivos) _dia.Items.Add(Ui.Dia(dia));
        _dia.SelectedIndex = 0;

        _curso.SelectedIndexChanged += (_, _) =>
        {
            CargarAsignaturas();
            RefrescarGrid();
        };

        Button btnProgramar = Ui.Boton("Programar clase");
        btnProgramar.Click += (_, _) => Programar();

        var fila1 = Ui.Fila(
            Ui.Etiqueta("Curso:"), _curso,
            Ui.Etiqueta("Asignatura:"), _asignatura,
            Ui.Etiqueta("Profesor:"), _profesor,
            Ui.Etiqueta("Aula:"), _aula);

        var fila2 = Ui.Fila(
            Ui.Etiqueta("Día:"), _dia,
            Ui.Etiqueta("Inicio:"), _inicio,
            Ui.Etiqueta("Fin:"), _fin,
            btnProgramar);

        Controls.Add(Ui.Apilar(fila1, fila2, _grid));
    }

    private void Programar()
    {
        Guid cursoId = Ui.IdSeleccionado(_curso);
        Guid asignaturaId = Ui.IdSeleccionado(_asignatura);
        Guid profesorId = Ui.IdSeleccionado(_profesor);
        Guid aulaId = Ui.IdSeleccionado(_aula);

        if (cursoId == Guid.Empty || asignaturaId == Guid.Empty || profesorId == Guid.Empty || aulaId == Guid.Empty)
        {
            Ui.Error("Seleccione curso, asignatura, profesor y aula.");
            return;
        }

        try
        {
            DayOfWeek dia = DiasLectivos[_dia.SelectedIndex];
            var horario = new Horario(cursoId, asignaturaId, profesorId, aulaId, dia, _inicio.Value.TimeOfDay, _fin.Value.TimeOfDay);
            Ui.Mostrar(_horarios.Programar(horario));
        }
        catch (ArgumentException ex)
        {
            Ui.Error(ex.Message);
        }

        RefrescarGrid();
    }

    /// <summary>Muestra las asignaturas del curso; si el curso no tiene ninguna, muestra todas.</summary>
    private void CargarAsignaturas()
    {
        Curso? curso = _cursos.ObtenerPorId(Ui.IdSeleccionado(_curso));
        IEnumerable<Asignatura> origen = _asignaturas.ObtenerTodos();

        if (curso != null && curso.AsignaturasIds.Count > 0)
            origen = origen.Where(a => curso.AsignaturasIds.Contains(a.Id));

        Ui.Llenar(_asignatura, origen.Select(a => new Opcion(a.Nombre, a.Id)));
    }

    private void RefrescarGrid()
    {
        Guid cursoId = Ui.IdSeleccionado(_curso);

        _grid.DataSource = _horarios.ObtenerPorCurso(cursoId)
            .OrderBy(h => h.Dia)
            .ThenBy(h => h.Inicio)
            .Select(h => new
            {
                Dia = Ui.Dia(h.Dia),
                Inicio = h.Inicio.ToString(@"hh\:mm"),
                Fin = h.Fin.ToString(@"hh\:mm"),
                Asignatura = _asignaturas.ObtenerPorId(h.AsignaturaId)?.Nombre ?? "?",
                Profesor = _profesores.ObtenerPorId(h.ProfesorId)?.NombreCompleto ?? "?",
                Aula = _aulas.ObtenerPorId(h.AulaId)?.Nombre ?? "?"
            })
            .ToList();
    }

    public void Refrescar()
    {
        Ui.Llenar(_curso, _cursos.ObtenerTodos().Select(c => new Opcion(c.Nombre, c.Id)));
        Ui.Llenar(_profesor, _profesores.ObtenerTodos().Select(p => new Opcion(p.NombreCompleto, p.Id)));
        Ui.Llenar(_aula, _aulas.ObtenerTodos().Select(a => new Opcion($"{a.Nombre} ({a.Capacidad})", a.Id)));
        CargarAsignaturas();
        RefrescarGrid();
    }
}

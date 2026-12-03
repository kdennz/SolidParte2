using ColegioApp.Dominio.Contratos;
using ColegioApp.Dominio.Entidades;

namespace ColegioApp.Presentacion;

public sealed class CursosControl : UserControl, IRefrescable
{
    private readonly IRepository<Curso> _cursos;
    private readonly IReadRepository<Profesor> _profesores;
    private readonly IReadRepository<Asignatura> _asignaturas;
    private readonly IReadRepository<Estudiante> _estudiantes;
    private readonly IInscripcionService _inscripciones;

    private readonly TextBox _nombre = Ui.Texto(110);
    private readonly NumericUpDown _anio = Ui.Numero(2000, 2100, DateTime.Today.Year, 0, 70);
    private readonly NumericUpDown _capacidad = Ui.Numero(1, 200, 25);
    private readonly ComboBox _titular = Ui.Combo(190);
    private readonly ComboBox _cursoAsignatura = Ui.Combo(150);
    private readonly ComboBox _asignatura = Ui.Combo(190);
    private readonly ComboBox _cursoInscripcion = Ui.Combo(150);
    private readonly ComboBox _estudiante = Ui.Combo(240);
    private readonly DataGridView _grid = Ui.CrearGrid();

    public CursosControl(
        IRepository<Curso> cursos,
        IReadRepository<Profesor> profesores,
        IReadRepository<Asignatura> asignaturas,
        IReadRepository<Estudiante> estudiantes,
        IInscripcionService inscripciones)
    {
        _cursos = cursos;
        _profesores = profesores;
        _asignaturas = asignaturas;
        _estudiantes = estudiantes;
        _inscripciones = inscripciones;

        Dock = DockStyle.Fill;

        Button btnCurso = Ui.Boton("Crear curso");
        btnCurso.Click += (_, _) => CrearCurso();

        Button btnAsignatura = Ui.Boton("Agregar asignatura al curso");
        btnAsignatura.Click += (_, _) => AgregarAsignatura();

        Button btnInscribir = Ui.Boton("Inscribir estudiante");
        btnInscribir.Click += (_, _) => Inscribir();

        var fila1 = Ui.Fila(
            Ui.Etiqueta("Curso:"), _nombre,
            Ui.Etiqueta("Año escolar:"), _anio,
            Ui.Etiqueta("Capacidad:"), _capacidad,
            Ui.Etiqueta("Profesor titular:"), _titular,
            btnCurso);

        var fila2 = Ui.Fila(
            Ui.Etiqueta("Curso:"), _cursoAsignatura,
            Ui.Etiqueta("Asignatura:"), _asignatura,
            btnAsignatura);

        var fila3 = Ui.Fila(
            Ui.Etiqueta("Curso:"), _cursoInscripcion,
            Ui.Etiqueta("Estudiante:"), _estudiante,
            btnInscribir);

        Controls.Add(Ui.Apilar(fila1, fila2, fila3, _grid));
    }

    private void CrearCurso()
    {
        try
        {
            var curso = new Curso(_nombre.Text, (int)_anio.Value, (int)_capacidad.Value);
            Guid titularId = Ui.IdSeleccionado(_titular);
            if (titularId != Guid.Empty) curso.AsignarTitular(titularId);

            _cursos.Agregar(curso);
            _nombre.Clear();
            Refrescar();
        }
        catch (ArgumentException ex)
        {
            Ui.Error(ex.Message);
        }
    }

    private void AgregarAsignatura()
    {
        Curso? curso = _cursos.ObtenerPorId(Ui.IdSeleccionado(_cursoAsignatura));
        Guid asignaturaId = Ui.IdSeleccionado(_asignatura);
        if (curso is null || asignaturaId == Guid.Empty)
        {
            Ui.Error("Seleccione un curso y una asignatura.");
            return;
        }

        curso.AgregarAsignatura(asignaturaId);
        Refrescar();
    }

    private void Inscribir()
    {
        Ui.Mostrar(_inscripciones.Inscribir(Ui.IdSeleccionado(_estudiante), Ui.IdSeleccionado(_cursoInscripcion)));
        Refrescar();
    }

    private string NombreProfesor(Guid? id)
    {
        if (id is null) return "(sin titular)";
        Profesor? profesor = _profesores.ObtenerPorId(id.Value);
        return profesor is null ? "(sin titular)" : profesor.NombreCompleto;
    }

    private string NombreAsignatura(Guid id)
    {
        Asignatura? asignatura = _asignaturas.ObtenerPorId(id);
        return asignatura is null ? "?" : asignatura.Nombre;
    }

    public void Refrescar()
    {
        var titulares = new List<Opcion> { new Opcion("(sin titular)", Guid.Empty) };
        titulares.AddRange(_profesores.ObtenerTodos().Select(p => new Opcion(p.NombreCompleto, p.Id)));
        Ui.Llenar(_titular, titulares);

        List<Opcion> cursos = _cursos.ObtenerTodos().Select(c => new Opcion(c.Nombre, c.Id)).ToList();
        Ui.Llenar(_cursoAsignatura, cursos);
        Ui.Llenar(_cursoInscripcion, cursos);

        Ui.Llenar(_asignatura, _asignaturas.ObtenerTodos().Select(a => new Opcion(a.Nombre, a.Id)));
        Ui.Llenar(_estudiante, _estudiantes.ObtenerTodos().Select(e => new Opcion($"{e.NombreCompleto} ({e.Matricula})", e.Id)));

        _grid.DataSource = _cursos.ObtenerTodos()
            .Select(c => new
            {
                c.Nombre,
                Anio = c.AnioEscolar,
                c.Capacidad,
                Titular = NombreProfesor(c.ProfesorTitularId),
                Inscritos = _inscripciones.ObtenerPorCurso(c.Id).Count,
                Asignaturas = string.Join(", ", c.AsignaturasIds.Select(NombreAsignatura))
            })
            .ToList();
    }
}

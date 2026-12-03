using ColegioApp.Infraestructura;

namespace ColegioApp.Presentacion;

public sealed class MainForm : Form
{
    private readonly TabControl _tabs = new TabControl { Dock = DockStyle.Fill };

    public MainForm(ContenedorDeServicios s)
    {
        Text = "Sistema de Gestión de Colegio";
        Width = 1180;
        Height = 740;
        MinimumSize = new Size(900, 600);
        StartPosition = FormStartPosition.CenterScreen;

        // Cada pantalla recibe únicamente las abstracciones que necesita (ISP + DIP).
        AgregarPestana("Personas",
            new PersonasControl(s.Registradores, s.PersonasLectura, s.Estudiantes, s.Padres, s.Familia));

        AgregarPestana("Aulas y asignaturas",
            new AulasAsignaturasControl(s.Aulas, s.Asignaturas));

        AgregarPestana("Cursos e inscripciones",
            new CursosControl(s.Cursos, s.Profesores, s.Asignaturas, s.Estudiantes, s.Inscripciones));

        AgregarPestana("Horarios",
            new HorariosControl(s.Horarios, s.Cursos, s.Asignaturas, s.Profesores, s.Aulas));

        AgregarPestana("Pagos",
            new PagosControl(s.Pagos, s.Estudiantes));

        AgregarPestana("Calificaciones",
            new CalificacionesControl(s.Calificaciones, s.Inscripciones, s.Cursos, s.Estudiantes, s.Asignaturas));

        _tabs.SelectedIndexChanged += (_, _) => RefrescarActual();
        Controls.Add(_tabs);
        Load += (_, _) => RefrescarActual();
    }

    private void AgregarPestana(string titulo, UserControl contenido)
    {
        var pagina = new TabPage(titulo);
        pagina.Controls.Add(contenido);
        _tabs.TabPages.Add(pagina);
    }

    private void RefrescarActual()
    {
        TabPage? pagina = _tabs.SelectedTab;
        if (pagina != null && pagina.Controls.Count > 0 && pagina.Controls[0] is IRefrescable refrescable)
            refrescable.Refrescar();
    }
}

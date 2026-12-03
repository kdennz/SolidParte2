using ColegioApp.Dominio.Entidades;

namespace ColegioApp.Infraestructura;

/// <summary>Carga datos de ejemplo para probar la aplicación al abrirla.</summary>
public static class DatosDemo
{
    public static void Cargar(ContenedorDeServicios s)
    {
        int anio = DateTime.Today.Year;

        // Aulas
        s.Aulas.Agregar(new Aula("Aula 101", 30, TipoAula.Regular));
        s.Aulas.Agregar(new Aula("Aula 102", 30, TipoAula.Regular));
        s.Aulas.Agregar(new Aula("Laboratorio de Ciencias", 24, TipoAula.Laboratorio));

        // Asignaturas
        var mat = new Asignatura("MAT101", "Matemáticas", 4, 5);
        var len = new Asignatura("LEN101", "Lengua Española", 4, 5);
        var cie = new Asignatura("CIE101", "Ciencias Naturales", 3, 4);
        var soc = new Asignatura("SOC101", "Ciencias Sociales", 3, 3);
        s.Asignaturas.Agregar(mat);
        s.Asignaturas.Agregar(len);
        s.Asignaturas.Agregar(cie);
        s.Asignaturas.Agregar(soc);

        // Personal
        var prof1 = new Profesor("María", "Gómez", "001-0000001-1", "maria.gomez@colegio.edu", "809-555-0101", new DateTime(1985, 3, 12), "Matemáticas");
        var prof2 = new Profesor("Carlos", "Pérez", "001-0000002-2", "carlos.perez@colegio.edu", "809-555-0102", new DateTime(1980, 7, 2), "Lengua Española");
        s.Profesores.Agregar(prof1);
        s.Profesores.Agregar(prof2);
        s.Administrativos.Agregar(new Administrativo("Laura", "Santos", "001-0000003-3", "laura.santos@colegio.edu", "809-555-0103", new DateTime(1990, 11, 20), "Secretaria académica"));

        // Familias y estudiantes (Ana y Luis son hermanos)
        var padre1 = new Padre("Roberto", "Martínez", "001-0000004-4", "roberto@correo.com", "809-555-0201", new DateTime(1978, 5, 5), "Ingeniero");
        var padre2 = new Padre("Carmen", "Díaz", "001-0000005-5", "carmen@correo.com", "809-555-0202", new DateTime(1982, 9, 9), "Contadora");
        s.Padres.Agregar(padre1);
        s.Padres.Agregar(padre2);

        var ana = new Estudiante("Ana", "Martínez", "", "", "", new DateTime(2012, 4, 15), "2026-001");
        var luis = new Estudiante("Luis", "Martínez", "", "", "", new DateTime(2014, 8, 21), "2026-002");
        var sofia = new Estudiante("Sofía", "Díaz", "", "", "", new DateTime(2012, 1, 30), "2026-003");
        s.Estudiantes.Agregar(ana);
        s.Estudiantes.Agregar(luis);
        s.Estudiantes.Agregar(sofia);

        s.Familia.Vincular(ana.Id, padre1.Id);
        s.Familia.Vincular(luis.Id, padre1.Id);
        s.Familia.Vincular(sofia.Id, padre2.Id);

        // Cursos
        var curso1 = new Curso("6to A", anio, 25);
        curso1.AsignarTitular(prof1.Id);
        curso1.AgregarAsignatura(mat.Id);
        curso1.AgregarAsignatura(len.Id);
        curso1.AgregarAsignatura(cie.Id);
        var curso2 = new Curso("4to B", anio, 2);
        curso2.AsignarTitular(prof2.Id);
        curso2.AgregarAsignatura(mat.Id);
        curso2.AgregarAsignatura(soc.Id);
        s.Cursos.Agregar(curso1);
        s.Cursos.Agregar(curso2);

        s.Inscripciones.Inscribir(ana.Id, curso1.Id);
        s.Inscripciones.Inscribir(sofia.Id, curso1.Id);
        s.Inscripciones.Inscribir(luis.Id, curso2.Id);
    }
}

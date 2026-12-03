namespace ColegioApp.Dominio.Entidades;

/// <summary>Nota de una evaluación de un estudiante en una asignatura (escala 0-100).</summary>
public class Calificacion : Entidad
{
    public Calificacion(Guid estudianteId, Guid cursoId, Guid asignaturaId, int periodo, string descripcion, decimal valor, decimal peso)
    {
        if (periodo < 1 || periodo > 4) throw new ArgumentException("El periodo debe estar entre 1 y 4.");
        if (valor < 0 || valor > 100) throw new ArgumentException("La nota debe estar entre 0 y 100.");
        if (peso <= 0) throw new ArgumentException("El peso debe ser mayor que cero.");
        EstudianteId = estudianteId;
        CursoId = cursoId;
        AsignaturaId = asignaturaId;
        Periodo = periodo;
        Descripcion = Requerido(descripcion, "Descripción");
        Valor = valor;
        Peso = peso;
    }

    public Guid EstudianteId { get; }
    public Guid CursoId { get; }
    public Guid AsignaturaId { get; }
    public int Periodo { get; }
    public string Descripcion { get; }
    public decimal Valor { get; }
    public decimal Peso { get; }
}

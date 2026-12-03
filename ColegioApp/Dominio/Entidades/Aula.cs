namespace ColegioApp.Dominio.Entidades;

public enum TipoAula
{
    Regular,
    Laboratorio,
    Informatica,
    Gimnasio
}

public class Aula : Entidad
{
    public Aula(string nombre, int capacidad, TipoAula tipo)
    {
        Nombre = Requerido(nombre, "Nombre");
        if (capacidad <= 0) throw new ArgumentException("La capacidad debe ser mayor que cero.");
        Capacidad = capacidad;
        Tipo = tipo;
    }

    public string Nombre { get; }
    public int Capacidad { get; }
    public TipoAula Tipo { get; }
}

namespace ColegioApp.Dominio.Entidades;

public class Asignatura : Entidad
{
    public Asignatura(string codigo, string nombre, int creditos, int horasSemanales)
    {
        Codigo = Requerido(codigo, "Código").ToUpperInvariant();
        Nombre = Requerido(nombre, "Nombre");
        if (creditos <= 0) throw new ArgumentException("Los créditos deben ser mayores que cero.");
        if (horasSemanales <= 0) throw new ArgumentException("Las horas semanales deben ser mayores que cero.");
        Creditos = creditos;
        HorasSemanales = horasSemanales;
    }

    public string Codigo { get; }
    public string Nombre { get; }
    public int Creditos { get; }
    public int HorasSemanales { get; }
}

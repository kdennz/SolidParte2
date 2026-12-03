namespace ColegioApp.Dominio.Entidades;

/// <summary>Base de todas las entidades: solo aporta identidad (SRP).</summary>
public abstract class Entidad
{
    public Guid Id { get; } = Guid.NewGuid();

    protected static string Requerido(string? valor, string campo)
    {
        if (string.IsNullOrWhiteSpace(valor))
            throw new ArgumentException($"El campo '{campo}' es obligatorio.");
        return valor.Trim();
    }
}

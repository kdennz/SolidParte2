namespace ColegioApp.Dominio;

/// <summary>Resultado simple de una operación de negocio (éxito o error con mensaje).</summary>
public sealed class Resultado
{
    private Resultado(bool exito, string mensaje)
    {
        Exito = exito;
        Mensaje = mensaje;
    }

    public bool Exito { get; }
    public string Mensaje { get; }

    public static Resultado Ok(string mensaje = "Operación realizada correctamente.") => new Resultado(true, mensaje);
    public static Resultado Error(string mensaje) => new Resultado(false, mensaje);
}

using ColegioApp.Dominio.Entidades;

namespace ColegioApp.Dominio.Contratos;

/// <summary>Estrategia para calcular la nota final a partir de las calificaciones.</summary>
public interface ICalculadoraNota
{
    string Nombre { get; }
    decimal Calcular(IReadOnlyList<Calificacion> notas);
}

/// <summary>Estrategia para convertir una nota numérica en literal y decidir si aprueba.</summary>
public interface IEscalaCalificacion
{
    string Literal(decimal promedio);
    bool Aprueba(decimal promedio);
}

/// <summary>Estrategia por método de pago: cada método define su recargo y cómo se procesa.</summary>
public interface IMetodoPago
{
    MetodoPago Tipo { get; }
    decimal CalcularRecargo(decimal montoNeto);
    void Procesar(Pago pago, DateTime fecha);
}

/// <summary>Política de descuento: se pueden sumar políticas nuevas sin tocar PagoService.</summary>
public interface IPoliticaDescuento
{
    string Nombre { get; }
    decimal Calcular(Pago pago, DateTime fechaPago);
}

/// <summary>Datos comunes para registrar cualquier tipo de persona.</summary>
public sealed record DatosPersona(string Nombres, string Apellidos, string Cedula, string Email, string Telefono, DateTime FechaNacimiento, string Extra);

/// <summary>OCP: un registrador por rol. Un nuevo rol = una clase nueva; la pantalla no cambia.</summary>
public interface IRegistradorPersona
{
    string Tipo { get; }
    string EtiquetaExtra { get; }
    void Registrar(DatosPersona datos);
}

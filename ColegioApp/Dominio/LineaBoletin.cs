namespace ColegioApp.Dominio;

/// <summary>Línea del boletín: promedio final de una asignatura.</summary>
public sealed record LineaBoletin(Guid AsignaturaId, decimal Promedio, string Literal, bool Aprobado);

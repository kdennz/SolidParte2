using ColegioApp.Dominio;
using ColegioApp.Dominio.Contratos;
using ColegioApp.Dominio.Entidades;

namespace ColegioApp.Aplicacion.Servicios;

public sealed class FamiliaService : IFamiliaService
{
    private readonly IReadRepository<Estudiante> _estudiantes;
    private readonly IReadRepository<Padre> _padres;

    public FamiliaService(IReadRepository<Estudiante> estudiantes, IReadRepository<Padre> padres)
    {
        _estudiantes = estudiantes;
        _padres = padres;
    }

    public Resultado Vincular(Guid estudianteId, Guid padreId)
    {
        Estudiante? estudiante = _estudiantes.ObtenerPorId(estudianteId);
        Padre? padre = _padres.ObtenerPorId(padreId);
        if (estudiante is null || padre is null)
            return Resultado.Error("Seleccione un estudiante y un padre/tutor.");

        estudiante.VincularPadre(padre.Id);
        padre.VincularHijo(estudiante.Id);
        return Resultado.Ok($"{padre.NombreCompleto} quedó vinculado(a) con {estudiante.NombreCompleto}.");
    }
}

using ColegioApp.Dominio;
using ColegioApp.Dominio.Contratos;
using ColegioApp.Dominio.Entidades;

namespace ColegioApp.Aplicacion.Servicios;

public sealed class HorarioService : IHorarioService
{
    private readonly IRepository<Horario> _horarios;
    private readonly IReadOnlyList<IReglaConflictoHorario> _reglas;

    public HorarioService(IRepository<Horario> horarios, IEnumerable<IReglaConflictoHorario> reglas)
    {
        _horarios = horarios;
        _reglas = reglas.ToList();
    }

    public Resultado Programar(Horario horario)
    {
        IReadOnlyList<Horario> existentes = _horarios.ObtenerTodos();

        foreach (IReglaConflictoHorario regla in _reglas)
        {
            string? conflicto = regla.Detectar(horario, existentes);
            if (conflicto is not null) return Resultado.Error(conflicto);
        }

        _horarios.Agregar(horario);
        return Resultado.Ok("Horario programado correctamente.");
    }

    public IReadOnlyList<Horario> ObtenerPorCurso(Guid cursoId) =>
        _horarios.ObtenerTodos().Where(h => h.CursoId == cursoId).ToList();
}

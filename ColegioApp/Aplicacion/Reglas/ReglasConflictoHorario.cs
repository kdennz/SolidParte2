using ColegioApp.Dominio.Contratos;
using ColegioApp.Dominio.Entidades;

namespace ColegioApp.Aplicacion.Reglas;

public sealed class ConflictoDeAulaRegla : IReglaConflictoHorario
{
    public string? Detectar(Horario nuevo, IReadOnlyList<Horario> existentes)
    {
        bool hayConflicto = existentes.Any(h => h.AulaId == nuevo.AulaId && h.Solapa(nuevo));
        return hayConflicto ? "El aula ya está ocupada en ese horario." : null;
    }
}

public sealed class ConflictoDeProfesorRegla : IReglaConflictoHorario
{
    public string? Detectar(Horario nuevo, IReadOnlyList<Horario> existentes)
    {
        bool hayConflicto = existentes.Any(h => h.ProfesorId == nuevo.ProfesorId && h.Solapa(nuevo));
        return hayConflicto ? "El profesor ya tiene otra clase en ese horario." : null;
    }
}

public sealed class ConflictoDeCursoRegla : IReglaConflictoHorario
{
    public string? Detectar(Horario nuevo, IReadOnlyList<Horario> existentes)
    {
        bool hayConflicto = existentes.Any(h => h.CursoId == nuevo.CursoId && h.Solapa(nuevo));
        return hayConflicto ? "El curso ya tiene otra clase en ese horario." : null;
    }
}

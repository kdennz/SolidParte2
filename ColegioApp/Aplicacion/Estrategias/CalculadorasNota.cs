using ColegioApp.Dominio.Contratos;
using ColegioApp.Dominio.Entidades;

namespace ColegioApp.Aplicacion.Estrategias;

public sealed class PromedioSimple : ICalculadoraNota
{
    public string Nombre => "Promedio simple";

    public decimal Calcular(IReadOnlyList<Calificacion> notas)
    {
        if (notas.Count == 0) return 0m;
        return Math.Round(notas.Average(n => n.Valor), 2);
    }
}

public sealed class PromedioPonderado : ICalculadoraNota
{
    public string Nombre => "Promedio ponderado por peso";

    public decimal Calcular(IReadOnlyList<Calificacion> notas)
    {
        if (notas.Count == 0) return 0m;
        decimal sumaPesos = notas.Sum(n => n.Peso);
        decimal sumaPonderada = notas.Sum(n => n.Valor * n.Peso);
        return Math.Round(sumaPonderada / sumaPesos, 2);
    }
}

public sealed class EscalaCalificacion : IEscalaCalificacion
{
    private const decimal NotaMinimaAprobatoria = 70m;

    public string Literal(decimal promedio)
    {
        if (promedio >= 90m) return "A";
        if (promedio >= 80m) return "B";
        if (promedio >= 70m) return "C";
        return "F";
    }

    public bool Aprueba(decimal promedio) => promedio >= NotaMinimaAprobatoria;
}

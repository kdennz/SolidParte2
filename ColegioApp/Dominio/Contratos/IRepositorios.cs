using ColegioApp.Dominio.Entidades;

namespace ColegioApp.Dominio.Contratos;

/// <summary>ISP: quien solo consulta depende solo de la lectura. 'out T' permite tratar un
/// IReadRepository&lt;Profesor&gt; como IReadRepository&lt;Persona&gt;.</summary>
public interface IReadRepository<out T> where T : Entidad
{
    T? ObtenerPorId(Guid id);
    IReadOnlyList<T> ObtenerTodos();
}

/// <summary>ISP: quien solo escribe depende solo de la escritura.</summary>
public interface IWriteRepository<in T> where T : Entidad
{
    void Agregar(T entidad);
    void Eliminar(Guid id);
}

public interface IRepository<T> : IReadRepository<T>, IWriteRepository<T> where T : Entidad
{
}

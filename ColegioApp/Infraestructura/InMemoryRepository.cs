using ColegioApp.Dominio.Contratos;
using ColegioApp.Dominio.Entidades;

namespace ColegioApp.Infraestructura;

/// <summary>Repositorio en memoria. Para usar una base de datos se crea otra implementación
/// de IRepository&lt;T&gt; y solo cambia ContenedorDeServicios (DIP).</summary>
public sealed class InMemoryRepository<T> : IRepository<T> where T : Entidad
{
    private readonly Dictionary<Guid, T> _datos = new Dictionary<Guid, T>();

    public T? ObtenerPorId(Guid id) => _datos.TryGetValue(id, out T? entidad) ? entidad : null;

    public IReadOnlyList<T> ObtenerTodos() => _datos.Values.ToList();

    public void Agregar(T entidad) => _datos[entidad.Id] = entidad;

    public void Eliminar(Guid id) => _datos.Remove(id);
}

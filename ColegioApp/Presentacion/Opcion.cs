namespace ColegioApp.Presentacion;

/// <summary>Elemento de ComboBox: texto visible + Id de la entidad.</summary>
internal sealed class Opcion
{
    public Opcion(string texto, Guid id)
    {
        Texto = texto;
        Id = id;
    }

    public string Texto { get; }
    public Guid Id { get; }

    public override string ToString() => Texto;
}

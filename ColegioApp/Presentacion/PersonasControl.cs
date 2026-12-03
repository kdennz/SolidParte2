using ColegioApp.Dominio.Contratos;
using ColegioApp.Dominio.Entidades;

namespace ColegioApp.Presentacion;

public sealed class PersonasControl : UserControl, IRefrescable
{
    private readonly IReadOnlyList<IRegistradorPersona> _registradores;
    private readonly IReadOnlyList<IReadRepository<Persona>> _fuentes;
    private readonly IReadRepository<Estudiante> _estudiantes;
    private readonly IReadRepository<Padre> _padres;
    private readonly IFamiliaService _familia;

    private readonly ComboBox _tipo = Ui.Combo(130);
    private readonly TextBox _nombres = Ui.Texto(110);
    private readonly TextBox _apellidos = Ui.Texto(110);
    private readonly TextBox _cedula = Ui.Texto(100);
    private readonly TextBox _email = Ui.Texto(150);
    private readonly TextBox _telefono = Ui.Texto(90);
    private readonly TextBox _extra = Ui.Texto(130);
    private readonly DateTimePicker _nacimiento = Ui.Fecha(new DateTime(2012, 1, 1));
    private readonly Label _lblExtra = Ui.Etiqueta("Dato:");
    private readonly ComboBox _cmbEstudiante = Ui.Combo(230);
    private readonly ComboBox _cmbPadre = Ui.Combo(230);
    private readonly DataGridView _grid = Ui.CrearGrid();

    public PersonasControl(
        IReadOnlyList<IRegistradorPersona> registradores,
        IReadOnlyList<IReadRepository<Persona>> fuentes,
        IReadRepository<Estudiante> estudiantes,
        IReadRepository<Padre> padres,
        IFamiliaService familia)
    {
        _registradores = registradores;
        _fuentes = fuentes;
        _estudiantes = estudiantes;
        _padres = padres;
        _familia = familia;

        Dock = DockStyle.Fill;

        foreach (IRegistradorPersona registrador in _registradores) _tipo.Items.Add(registrador.Tipo);
        _tipo.SelectedIndexChanged += (_, _) => ActualizarEtiqueta();
        if (_tipo.Items.Count > 0) _tipo.SelectedIndex = 0;

        Button btnAgregar = Ui.Boton("Agregar persona");
        btnAgregar.Click += (_, _) => Agregar();

        Button btnVincular = Ui.Boton("Vincular padre/tutor con estudiante");
        btnVincular.Click += (_, _) =>
        {
            Ui.Mostrar(_familia.Vincular(Ui.IdSeleccionado(_cmbEstudiante), Ui.IdSeleccionado(_cmbPadre)));
            Refrescar();
        };

        var fila1 = Ui.Fila(
            Ui.Etiqueta("Tipo:"), _tipo,
            Ui.Etiqueta("Nombres:"), _nombres,
            Ui.Etiqueta("Apellidos:"), _apellidos,
            Ui.Etiqueta("Cédula:"), _cedula);

        var fila2 = Ui.Fila(
            Ui.Etiqueta("Email:"), _email,
            Ui.Etiqueta("Teléfono:"), _telefono,
            Ui.Etiqueta("Nacimiento:"), _nacimiento,
            _lblExtra, _extra,
            btnAgregar);

        var fila3 = Ui.Fila(
            Ui.Etiqueta("Estudiante:"), _cmbEstudiante,
            Ui.Etiqueta("Padre/Tutor:"), _cmbPadre,
            btnVincular);

        Controls.Add(Ui.Apilar(fila1, fila2, fila3, _grid));
    }

    private void ActualizarEtiqueta()
    {
        int indice = _tipo.SelectedIndex;
        if (indice >= 0 && indice < _registradores.Count)
            _lblExtra.Text = _registradores[indice].EtiquetaExtra;
    }

    private void Agregar()
    {
        int indice = _tipo.SelectedIndex;
        if (indice < 0) return;

        try
        {
            var datos = new DatosPersona(
                _nombres.Text, _apellidos.Text, _cedula.Text, _email.Text,
                _telefono.Text, _nacimiento.Value.Date, _extra.Text);

            _registradores[indice].Registrar(datos);

            _nombres.Clear();
            _apellidos.Clear();
            _cedula.Clear();
            _email.Clear();
            _telefono.Clear();
            _extra.Clear();
            Refrescar();
        }
        catch (ArgumentException ex)
        {
            Ui.Error(ex.Message);
        }
    }

    public void Refrescar()
    {
        _grid.DataSource = _fuentes
            .SelectMany(f => f.ObtenerTodos())
            .OrderBy(p => p.Rol)
            .ThenBy(p => p.Apellidos)
            .Select(p => new
            {
                p.Rol,
                Nombre = p.NombreCompleto,
                Detalle = p.Detalle,
                p.Cedula,
                p.Email,
                p.Telefono
            })
            .ToList();

        Ui.Llenar(_cmbEstudiante, _estudiantes.ObtenerTodos()
            .Select(e => new Opcion($"{e.NombreCompleto} ({e.Matricula})", e.Id)));

        Ui.Llenar(_cmbPadre, _padres.ObtenerTodos()
            .Select(p => new Opcion(p.NombreCompleto, p.Id)));
    }
}

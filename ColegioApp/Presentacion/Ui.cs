using ColegioApp.Dominio;

namespace ColegioApp.Presentacion;

/// <summary>Utilidades para construir las pantallas en código (sin diseñador).</summary>
internal static class Ui
{
    public static DataGridView CrearGrid()
    {
        return new DataGridView
        {
            Dock = DockStyle.Fill,
            ReadOnly = true,
            AllowUserToAddRows = false,
            AllowUserToDeleteRows = false,
            AllowUserToResizeRows = false,
            MultiSelect = false,
            RowHeadersVisible = false,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
            BackgroundColor = SystemColors.Window
        };
    }

    public static Label Etiqueta(string texto) =>
        new Label { Text = texto, AutoSize = true, Margin = new Padding(8, 9, 2, 0) };

    public static TextBox Texto(int ancho = 120) =>
        new TextBox { Width = ancho, Margin = new Padding(2, 5, 6, 3) };

    public static ComboBox Combo(int ancho = 160) =>
        new ComboBox { Width = ancho, DropDownStyle = ComboBoxStyle.DropDownList, Margin = new Padding(2, 5, 6, 3) };

    public static Button Boton(string texto) =>
        new Button { Text = texto, AutoSize = true, Margin = new Padding(8, 3, 2, 3), Padding = new Padding(6, 1, 6, 1) };

    public static DateTimePicker Fecha(DateTime inicial) =>
        new DateTimePicker { Format = DateTimePickerFormat.Short, Width = 105, Value = inicial, Margin = new Padding(2, 5, 6, 3) };

    public static DateTimePicker Hora(int horaInicial) =>
        new DateTimePicker
        {
            Format = DateTimePickerFormat.Time,
            ShowUpDown = true,
            Width = 95,
            Value = DateTime.Today.AddHours(horaInicial),
            Margin = new Padding(2, 5, 6, 3)
        };

    public static NumericUpDown Numero(decimal minimo, decimal maximo, decimal valor, int decimales = 0, int ancho = 75)
    {
        return new NumericUpDown
        {
            Minimum = minimo,
            Maximum = maximo,
            DecimalPlaces = decimales,
            Increment = decimales > 0 ? 0.5m : 1m,
            Value = valor,
            Width = ancho,
            Margin = new Padding(2, 5, 6, 3)
        };
    }

    /// <summary>Fila horizontal de controles (etiquetas, campos, botones).</summary>
    public static FlowLayoutPanel Fila(params Control[] controles)
    {
        var fila = new FlowLayoutPanel
        {
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            WrapContents = true,
            Padding = new Padding(4)
        };
        fila.Controls.AddRange(controles);
        return fila;
    }

    /// <summary>Apila controles verticalmente: las tablas se reparten el espacio y el resto ocupa su alto.</summary>
    public static TableLayoutPanel Apilar(params Control[] filas)
    {
        var tabla = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = filas.Length
        };
        tabla.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));

        for (int i = 0; i < filas.Length; i++)
        {
            bool esTabla = filas[i] is DataGridView;
            tabla.RowStyles.Add(esTabla ? new RowStyle(SizeType.Percent, 100f) : new RowStyle(SizeType.AutoSize));
            filas[i].Dock = DockStyle.Fill;
            tabla.Controls.Add(filas[i], 0, i);
        }
        return tabla;
    }

    public static void Llenar(ComboBox combo, IEnumerable<Opcion> opciones)
    {
        Guid previo = IdSeleccionado(combo);
        combo.Items.Clear();
        foreach (Opcion opcion in opciones) combo.Items.Add(opcion);
        if (combo.Items.Count == 0) return;

        int indice = 0;
        for (int i = 0; i < combo.Items.Count; i++)
        {
            if (combo.Items[i] is Opcion o && o.Id == previo)
            {
                indice = i;
                break;
            }
        }
        combo.SelectedIndex = indice;
    }

    public static Guid IdSeleccionado(ComboBox combo) =>
        combo.SelectedItem is Opcion o ? o.Id : Guid.Empty;

    public static void OcultarColumna(DataGridView grid, string nombre)
    {
        DataGridViewColumn? columna = grid.Columns[nombre];
        if (columna != null) columna.Visible = false;
    }

    public static string Dia(DayOfWeek dia)
    {
        switch (dia)
        {
            case DayOfWeek.Monday: return "Lunes";
            case DayOfWeek.Tuesday: return "Martes";
            case DayOfWeek.Wednesday: return "Miércoles";
            case DayOfWeek.Thursday: return "Jueves";
            case DayOfWeek.Friday: return "Viernes";
            case DayOfWeek.Saturday: return "Sábado";
            default: return "Domingo";
        }
    }

    public static void Info(string mensaje) =>
        MessageBox.Show(mensaje, "Colegio", MessageBoxButtons.OK, MessageBoxIcon.Information);

    public static void Error(string mensaje) =>
        MessageBox.Show(mensaje, "Colegio", MessageBoxButtons.OK, MessageBoxIcon.Warning);

    public static void Mostrar(Resultado resultado)
    {
        if (resultado.Exito) Info(resultado.Mensaje);
        else Error(resultado.Mensaje);
    }
}

using AgendaContactos.Controls;
using AgendaContactos.Services;

namespace AgendaContactos;

/// <summary>Pantalla 3: buscar contactos por nombre, teléfono o correo (filtra mientras escribes).</summary>
public class FormBuscar : FormBase
{
    private readonly AgendaService _servicio;
    private readonly TablaContactos _tabla = new();
    private readonly Label _lblContador = new();
    private readonly CampoTexto _txtBuscar = new();

    public FormBuscar(AgendaService servicio)
    {
        _servicio = servicio;
        Construir();
        Refrescar();
    }

    private void Construir()
    {
        Text = "BUSCAR CONTACTOS♥";
        ClientSize = new Size(880, 580);
        MinimumSize = new Size(760, 480);
        Padding = new Padding(16, 0, 16, 16);

        var marco = new PanelMarco { Dock = DockStyle.Fill };

        _tabla.Dock = DockStyle.Fill;
        _tabla.KeyDown += (_, e) =>
        {
            if (e.KeyCode == Keys.Delete) Eliminar();
        };

        // Pie con el botón eliminar
        var pie = new Panel
        {
            Dock = DockStyle.Bottom,
            Height = 54,
            BackColor = Color.Transparent,
            Padding = new Padding(0, 12, 0, 0),
        };
        var btnEliminar = Estilo.CrearBoton("🗑  ELIMINAR SELECCIONADO", 240, (_, _) => Eliminar());
        btnEliminar.Dock = DockStyle.Left;
        pie.Controls.Add(btnEliminar);

        // Fila con la caja de búsqueda
        _txtBuscar.Dock = DockStyle.Fill;
        _txtBuscar.PlaceholderText = "Escribe un nombre, teléfono o correo...";
        _txtBuscar.Caja.TextChanged += (_, _) => Refrescar();
        var filaBusqueda = new Panel
        {
            Dock = DockStyle.Top,
            Height = 52,
            BackColor = Color.Transparent,
            Padding = new Padding(0, 6, 0, 8),
        };
        filaBusqueda.Controls.Add(_txtBuscar);

        // Encabezado del marco: título + contador
        var encabezado = new Panel { Dock = DockStyle.Top, Height = 46, BackColor = Color.Transparent };
        var titulo = new Label
        {
            Text = "🔍  BUSCAR CONTACTO",
            Dock = DockStyle.Left,
            AutoSize = false,
            Width = 320,
            TextAlign = ContentAlignment.MiddleLeft,
            Font = new Font("Segoe UI", 13f, FontStyle.Bold),
            ForeColor = Estilo.Violeta,
            BackColor = Color.Transparent,
        };
        _lblContador.Dock = DockStyle.Fill;
        _lblContador.TextAlign = ContentAlignment.MiddleRight;
        _lblContador.Font = new Font("Segoe UI", 11f, FontStyle.Bold);
        _lblContador.ForeColor = Estilo.Violeta;
        _lblContador.BackColor = Color.Transparent;
        encabezado.Controls.Add(_lblContador);
        encabezado.Controls.Add(titulo);

        // Orden de acoplamiento: Fill primero; arriba, el último agregado queda más arriba
        marco.Controls.Add(_tabla);
        marco.Controls.Add(pie);
        marco.Controls.Add(filaBusqueda);
        marco.Controls.Add(encabezado);

        Controls.Add(marco);
        Controls.Add(Estilo.BarraSuperior("Encuentra a esa persona especial ♥", (_, _) => Close()));
    }

    protected override void OnShown(EventArgs e)
    {
        base.OnShown(e);
        _txtBuscar.Caja.Focus();
    }

    private void Refrescar()
    {
        var resultados = _servicio.Buscar(_txtBuscar.Texto).ToList();
        _tabla.Cargar(resultados);
        _lblContador.Text = resultados.Count == 1 ? "👥  1 resultado" : $"👥  {resultados.Count} resultados";
    }

    private void Eliminar()
    {
        var contacto = _tabla.ContactoSeleccionado;
        if (contacto is null)
        {
            MessageBox.Show("Selecciona un contacto de la tabla para eliminarlo.", "Sin selección",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var respuesta = MessageBox.Show($"¿Eliminar a «{contacto.Nombre}» de tu agenda?",
            "Confirmar eliminación", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
        if (respuesta != DialogResult.Yes) return;

        _servicio.Eliminar(contacto);
        Refrescar();
    }
}

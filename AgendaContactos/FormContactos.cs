using AgendaContactos.Controls;
using AgendaContactos.Services;

namespace AgendaContactos;

/// <summary>Pantalla 2: «Mis contactos» con la tabla completa y opción de eliminar.</summary>
public class FormContactos : FormBase
{
    private readonly AgendaService _servicio;
    private readonly TablaContactos _tabla = new();
    private readonly Label _lblContador = new();

    public FormContactos(AgendaService servicio)
    {
        _servicio = servicio;
        Construir();
        Refrescar();
    }

    private void Construir()
    {
        Text = "MI AGENDA DE CONTACTOS♥";
        ClientSize = new Size(880, 580);
        MinimumSize = new Size(760, 480);
        Padding = new Padding(16, 0, 16, 16);

        var marco = new PanelMarco { Dock = DockStyle.Fill };

        // Tabla (ocupa el centro)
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

        // Encabezado del marco: título + contador
        var encabezado = new Panel { Dock = DockStyle.Top, Height = 46, BackColor = Color.Transparent };
        var titulo = new Label
        {
            Text = "👥  MIS CONTACTOS",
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

        // Orden de acoplamiento: Fill primero, luego los bordes
        marco.Controls.Add(_tabla);
        marco.Controls.Add(pie);
        marco.Controls.Add(encabezado);

        Controls.Add(marco);
        Controls.Add(Estilo.BarraSuperior("Aquí están todos tus contactos ♥", (_, _) => Close()));
    }

    private void Refrescar()
    {
        _tabla.Cargar(_servicio.Buscar(null));
        int total = _servicio.Contactos.Count;
        _lblContador.Text = total == 1 ? "👥  1 contacto" : $"👥  {total} contactos";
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

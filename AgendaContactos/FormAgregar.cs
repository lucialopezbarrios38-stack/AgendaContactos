using AgendaContactos.Controls;
using AgendaContactos.Models;
using AgendaContactos.Services;

namespace AgendaContactos;

/// <summary>Pantalla 1 (inicio): registrar un contacto. Desde aquí se va a «Ver» y «Buscar».</summary>
public class FormAgregar : FormBase
{
    private readonly AgendaService _servicio;
    private readonly ErrorProvider _error = new() { BlinkStyle = ErrorBlinkStyle.NeverBlink };

    private CampoTexto _txtNombre = null!;
    private CampoTexto _txtTelefono = null!;
    private CampoTexto _txtCorreo = null!;
    private RadioButton _rbSi = null!;
    private RadioButton _rbNo = null!;
    private ComboBox _cmbDia = null!;

    public FormAgregar(AgendaService servicio)
    {
        _servicio = servicio;
        Construir();
    }

    // =====================================================================
    //  Interfaz
    // =====================================================================
    private void Construir()
    {
        Text = "AGENDA DE CONTACTOS♥";
        ClientSize = new Size(540, 650);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;

        // Decoración y título
        CrearEtiqueta("♥", 22, 38, 10f);
        CrearEtiqueta("♥", 488, 122, 10f);

        var titulo = CrearEtiqueta("📖 AGENDA DE CONTACTOS", 0, 18, 18f, Estilo.Azul);
        titulo.AutoSize = false;
        titulo.Width = ClientSize.Width;
        titulo.Height = 44;
        titulo.TextAlign = ContentAlignment.MiddleCenter;

        var lema = CrearEtiqueta("tus contactos siempre contigo ♥", 0, 64, 10f, Estilo.Azul, FontStyle.Bold);
        lema.AutoSize = false;
        lema.Width = ClientSize.Width;
        lema.Height = 28;
        lema.TextAlign = ContentAlignment.MiddleCenter;
        lema.Font = Estilo.Script(10f, FontStyle.Bold);

        CrearEtiqueta("➕👤 AGREGAR CONTACTO", 30, 118, 12f);

        // Campos
        CrearEtiqueta("👤 NOMBRE:", 30, 168);
        _txtNombre = Campo(30, 196);

        CrearEtiqueta("📞 TELÉFONO", 30, 250);
        _txtTelefono = Campo(30, 278);

        CrearEtiqueta("✉ CORREO ELECTRÓNICO", 30, 332);
        _txtCorreo = Campo(30, 360);

        // ¿Tiene cita?
        CrearEtiqueta("📅 TIENES CITA", 30, 416);

        _cmbDia = new ComboBox
        {
            Left = 370,
            Top = 412,
            Width = 140,
            DropDownStyle = ComboBoxStyle.DropDownList,
            Font = new Font("Segoe UI", 10.5f),
            Enabled = false,
        };
        _cmbDia.Items.AddRange(Contacto.DiasSemana);
        _cmbDia.SelectedItem = Contacto.DiaDeHoy();
        Controls.Add(_cmbDia);

        _rbSi = new RadioButton { Text = "SÍ", Left = 70, Top = 456, AutoSize = true, BackColor = Color.Transparent };
        _rbNo = new RadioButton { Text = "NO", Left = 160, Top = 456, AutoSize = true, BackColor = Color.Transparent, Checked = true };
        _rbSi.CheckedChanged += (_, _) => _cmbDia.Enabled = _rbSi.Checked;
        Controls.Add(_rbSi);
        Controls.Add(_rbNo);

        // Botones
        var btnGuardar = Estilo.CrearBoton("💾  GUARDAR", 112, (_, _) => Guardar());
        var btnVer = Estilo.CrearBoton("👁  VER", 112, (_, _) => Navegar(() => new FormContactos(_servicio)));
        var btnBuscar = Estilo.CrearBoton("🔍  BUSCAR", 112, (_, _) => Navegar(() => new FormBuscar(_servicio)));
        var btnLimpiar = Estilo.CrearBoton("🧹  LIMPIAR", 112, (_, _) => Limpiar());
        btnGuardar.Location = new Point(30, 520);
        btnVer.Location = new Point(150, 520);
        btnBuscar.Location = new Point(270, 520);
        btnLimpiar.Location = new Point(390, 520);
        Controls.Add(btnGuardar);
        Controls.Add(btnVer);
        Controls.Add(btnBuscar);
        Controls.Add(btnLimpiar);
        AcceptButton = btnGuardar;

        // Pie
        var pie = CrearEtiqueta("✿ Un espacio para guardar momentos y personas especiales.", 0, 595, 9f);
        pie.AutoSize = false;
        pie.Width = ClientSize.Width;
        pie.Height = 30;
        pie.TextAlign = ContentAlignment.MiddleCenter;
        pie.Font = Estilo.Script(9f);
    }

    private CampoTexto Campo(int x, int y)
    {
        var campo = new CampoTexto { Left = x, Top = y, Width = 470 };
        Controls.Add(campo);
        return campo;
    }

    // =====================================================================
    //  Acciones
    // =====================================================================
    private void Guardar()
    {
        if (!Validar()) return;

        var contacto = new Contacto
        {
            Nombre = _txtNombre.Texto.Trim(),
            Telefono = _txtTelefono.Texto.Trim(),
            Correo = _txtCorreo.Texto.Trim(),
            TieneCita = _rbSi.Checked,
            DiaCita = _rbSi.Checked ? _cmbDia.SelectedItem?.ToString() ?? string.Empty : string.Empty,
        };
        _servicio.Agregar(contacto);

        MessageBox.Show($"¡Contacto «{contacto.Nombre}» guardado! ♥", "Agenda de contactos",
            MessageBoxButtons.OK, MessageBoxIcon.Information);
        Limpiar();
    }

    private bool Validar()
    {
        _error.Clear();
        Control? primerError = null;

        void Marcar(Control control, string mensaje)
        {
            _error.SetError(control, mensaje);
            primerError ??= control;
        }

        if (string.IsNullOrWhiteSpace(_txtNombre.Texto))
            Marcar(_txtNombre, "El nombre es obligatorio.");

        if (string.IsNullOrWhiteSpace(_txtTelefono.Texto))
            Marcar(_txtTelefono, "El teléfono es obligatorio.");
        else if (!Validador.TelefonoValido(_txtTelefono.Texto))
            Marcar(_txtTelefono, "Teléfono no válido: usa solo números (7 a 15 dígitos), espacios, +, - y paréntesis.");

        if (!string.IsNullOrWhiteSpace(_txtCorreo.Texto) && !Validador.CorreoValido(_txtCorreo.Texto))
            Marcar(_txtCorreo, "Correo no válido. Ejemplo: nombre@dominio.com");

        if (_rbSi.Checked && _cmbDia.SelectedIndex < 0)
            Marcar(_cmbDia, "Elige el día de la cita.");

        if (primerError == null) return true;

        MessageBox.Show("Revisa los campos marcados con el ícono rojo.", "Datos incompletos o inválidos",
            MessageBoxButtons.OK, MessageBoxIcon.Warning);

        if (primerError is CampoTexto campo) campo.Caja.Focus();
        else primerError.Focus();
        return false;
    }

    private void Limpiar()
    {
        _error.Clear();
        _txtNombre.Texto = string.Empty;
        _txtTelefono.Texto = string.Empty;
        _txtCorreo.Texto = string.Empty;
        _rbNo.Checked = true;
        _cmbDia.SelectedItem = Contacto.DiaDeHoy();
        _txtNombre.Caja.Focus();
    }

    /// <summary>Oculta esta pantalla, muestra la otra y vuelve al cerrarla.</summary>
    private void Navegar(Func<Form> crearDestino)
    {
        Hide();
        using (var destino = crearDestino())
        {
            destino.ShowDialog();
        }
        Show();
        Activate();
    }
}

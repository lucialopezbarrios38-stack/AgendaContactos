namespace AgendaContactos.Controls;

/// <summary>Paleta (azul cielo → verde pastel, texto violeta) y fábricas de controles.</summary>
public static class Estilo
{
    public static readonly Color FondoSuperior = Color.FromArgb(165, 212, 246);
    public static readonly Color FondoInferior = Color.FromArgb(238, 248, 214);
    public static readonly Color Violeta = Color.BlueViolet;
    public static readonly Color Azul = Color.FromArgb(55, 75, 205);
    public static readonly Color Texto = Color.FromArgb(45, 45, 95);
    public static readonly Color Campo = Color.FromArgb(244, 250, 226);
    public static readonly Color Linea = Color.FromArgb(120, 130, 190);

    /// <summary>Fuente manuscrita de Windows; si no existe, GDI+ usa una de respaldo.</summary>
    public static Font Script(float tamano, FontStyle estilo = FontStyle.Italic) =>
        new("Segoe Script", tamano, estilo);

    public static Button CrearBoton(string texto, int ancho, EventHandler? alClic = null)
    {
        var boton = new Button
        {
            Text = texto,
            Width = ancho,
            Height = 38,
            FlatStyle = FlatStyle.Flat,
            UseVisualStyleBackColor = false,
            BackColor = Color.FromArgb(240, 237, 255),
            ForeColor = Violeta,
            Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
            Cursor = Cursors.Hand,
        };
        boton.FlatAppearance.BorderColor = Color.FromArgb(150, 130, 230);
        boton.FlatAppearance.MouseOverBackColor = Color.FromArgb(225, 219, 252);
        boton.FlatAppearance.MouseDownBackColor = Color.FromArgb(210, 202, 250);
        if (alClic != null) boton.Click += alClic;
        return boton;
    }

    /// <summary>Barra superior con «← Volver a inicio» a la izquierda y una frase a la derecha.</summary>
    public static Panel BarraSuperior(string frase, EventHandler alVolver)
    {
        var barra = new Panel
        {
            Dock = DockStyle.Top,
            Height = 64,
            BackColor = Color.Transparent,
            Padding = new Padding(16, 14, 16, 10),
        };

        var etiqueta = new Label
        {
            Text = frase,
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleRight,
            Font = Script(9.5f, FontStyle.Bold | FontStyle.Italic),
            ForeColor = Azul,
            BackColor = Color.Transparent,
        };
        var volver = CrearBoton("←  Volver a inicio", 175, alVolver);
        volver.Dock = DockStyle.Left;

        barra.Controls.Add(etiqueta);   // Fill primero
        barra.Controls.Add(volver);
        return barra;
    }
}

namespace AgendaContactos.Controls;

/// <summary>Caja de texto estilo «subrayado» con fondo verde pastel.</summary>
public class CampoTexto : Panel
{
    public TextBox Caja { get; } = new();

    public string PlaceholderText
    {
        get => Caja.PlaceholderText;
        set => Caja.PlaceholderText = value;
    }

    public string Texto
    {
        get => Caja.Text;
        set => Caja.Text = value;
    }

    public CampoTexto()
    {
        DoubleBuffered = true;
        Height = 36;
        BackColor = Estilo.Campo;
        Padding = new Padding(10, 9, 10, 4);

        Caja.BorderStyle = BorderStyle.None;
        Caja.BackColor = Estilo.Campo;
        Caja.ForeColor = Estilo.Texto;
        Caja.Font = new Font("Segoe UI", 11f);
        Caja.Dock = DockStyle.Fill;
        Caja.Enter += (_, _) => Invalidate();
        Caja.Leave += (_, _) => Invalidate();
        Controls.Add(Caja);

        Click += (_, _) => Caja.Focus();
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        bool enfocado = Caja.Focused;
        using var lapiz = new Pen(enfocado ? Estilo.Violeta : Estilo.Linea, enfocado ? 2f : 1f);
        int y = Height - 2;
        e.Graphics.DrawLine(lapiz, 0, y, Width, y);
    }
}

namespace AgendaContactos.Controls;

/// <summary>Panel transparente con un marco fino (como el de «Mis contactos»).</summary>
public class PanelMarco : Panel
{
    public PanelMarco()
    {
        DoubleBuffered = true;
        ResizeRedraw = true;
        BackColor = Color.Transparent;
        Padding = new Padding(20);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        if (Width < 20 || Height < 20) return;
        using var lapiz = new Pen(Estilo.Linea);
        e.Graphics.DrawRectangle(lapiz, 6, 6, Width - 13, Height - 13);
    }
}

using System.Drawing.Drawing2D;

namespace AgendaContactos.Controls;

/// <summary>Formulario base con fondo degradado azul cielo → verde pastel.</summary>
public class FormBase : Form
{
    public FormBase()
    {
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        DoubleBuffered = true;
        ResizeRedraw = true;
        Font = new Font("Segoe UI", 10f);
        ForeColor = Estilo.Violeta;
        BackColor = Estilo.FondoSuperior;
        StartPosition = FormStartPosition.CenterScreen;
    }

    protected override void OnPaintBackground(PaintEventArgs e)
    {
        if (ClientRectangle.Width <= 0 || ClientRectangle.Height <= 0)
        {
            base.OnPaintBackground(e);
            return;
        }

        using var pincel = new LinearGradientBrush(
            ClientRectangle, Estilo.FondoSuperior, Estilo.FondoInferior, 65f);
        e.Graphics.FillRectangle(pincel, ClientRectangle);
    }

    /// <summary>Crea una etiqueta transparente y la agrega al formulario.</summary>
    protected Label CrearEtiqueta(string texto, int x, int y, float tamano = 10.5f,
                                  Color? color = null, FontStyle estilo = FontStyle.Regular)
    {
        var etiqueta = new Label
        {
            Text = texto,
            Left = x,
            Top = y,
            AutoSize = true,
            BackColor = Color.Transparent,
            ForeColor = color ?? Estilo.Violeta,
            Font = new Font("Segoe UI", tamano, estilo),
        };
        Controls.Add(etiqueta);
        return etiqueta;
    }
}

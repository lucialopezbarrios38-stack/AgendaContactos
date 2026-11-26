using AgendaContactos.Models;

namespace AgendaContactos.Controls;

/// <summary>Tabla con columnas NOMBRE, TELÉFONO, CORREO y TIENE CITA.</summary>
public class TablaContactos : DataGridView
{
    public TablaContactos()
    {
        DoubleBuffered = true;
        ReadOnly = true;
        AllowUserToAddRows = false;
        AllowUserToDeleteRows = false;
        AllowUserToResizeRows = false;
        SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        MultiSelect = false;
        BackgroundColor = Color.FromArgb(247, 251, 238);
        BorderStyle = BorderStyle.FixedSingle;
        CellBorderStyle = DataGridViewCellBorderStyle.Single;
        GridColor = Color.FromArgb(150, 160, 205);
        EnableHeadersVisualStyles = false;
        ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        ColumnHeadersHeight = 36;
        RowHeadersWidth = 28;
        RowTemplate.Height = 30;
        AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

        ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
        {
            BackColor = Color.FromArgb(232, 238, 250),
            ForeColor = Estilo.Violeta,
            Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
            SelectionBackColor = Color.FromArgb(232, 238, 250),
            SelectionForeColor = Estilo.Violeta,
            Alignment = DataGridViewContentAlignment.MiddleLeft,
        };
        RowHeadersDefaultCellStyle = new DataGridViewCellStyle
        {
            BackColor = Color.FromArgb(232, 238, 250),
            SelectionBackColor = Color.FromArgb(232, 238, 250),
        };
        DefaultCellStyle = new DataGridViewCellStyle
        {
            BackColor = Color.FromArgb(247, 251, 238),
            ForeColor = Estilo.Texto,
            Font = new Font("Segoe UI", 10f),
            SelectionBackColor = Color.FromArgb(214, 204, 250),
            SelectionForeColor = Color.Black,
        };

        Columns.Add("nombre", "NOMBRE 👤");
        Columns.Add("telefono", "TELÉFONO 📱");
        Columns.Add("correo", "CORREO ✉");
        Columns.Add("cita", "TIENE CITA ♥");
    }

    public Contacto? ContactoSeleccionado =>
        SelectedRows.Count > 0 ? SelectedRows[0].Tag as Contacto : null;

    public void Cargar(IEnumerable<Contacto> contactos)
    {
        var seleccionado = ContactoSeleccionado;
        Rows.Clear();

        foreach (var c in contactos)
        {
            int indice = Rows.Add(
                c.Nombre,
                c.Telefono,
                string.IsNullOrWhiteSpace(c.Correo) ? "—" : c.Correo,
                c.TieneCita ? $"Sí ({c.DiaCita})" : "No");
            Rows[indice].Tag = c;
            if (c == seleccionado) Rows[indice].Selected = true;
        }

        if (seleccionado == null) ClearSelection();
    }
}

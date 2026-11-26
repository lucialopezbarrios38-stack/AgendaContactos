namespace AgendaContactos.Models;

public class Contacto
{
    public static readonly string[] DiasSemana =
        { "lunes", "martes", "miércoles", "jueves", "viernes", "sábado", "domingo" };

    public string Nombre { get; set; } = string.Empty;
    public string Telefono { get; set; } = string.Empty;
    public string Correo { get; set; } = string.Empty;
    public bool TieneCita { get; set; }
    public string DiaCita { get; set; } = string.Empty;

    /// <summary>Nombre en español del día de hoy (para preseleccionar el combo).</summary>
    public static string DiaDeHoy() => DiasSemana[((int)DateTime.Today.DayOfWeek + 6) % 7];
}

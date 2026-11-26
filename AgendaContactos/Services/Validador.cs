using System.Text.RegularExpressions;

namespace AgendaContactos.Services;

public static class Validador
{
    private static readonly Regex PatronCorreo = new(
        @"^[A-Za-z0-9._%+\-]+@[A-Za-z0-9\-]+(\.[A-Za-z0-9\-]+)*\.[A-Za-z]{2,}$",
        RegexOptions.Compiled);

    private static readonly Regex PatronTelefono = new(@"^[0-9+\-\s()]+$", RegexOptions.Compiled);

    /// <summary>Formato válido de correo (ej. nombre@dominio.com).</summary>
    public static bool CorreoValido(string? correo) =>
        !string.IsNullOrWhiteSpace(correo) && PatronCorreo.IsMatch(correo.Trim());

    /// <summary>Solo dígitos, espacios, +, -, paréntesis; entre 7 y 15 dígitos.</summary>
    public static bool TelefonoValido(string? telefono)
    {
        if (string.IsNullOrWhiteSpace(telefono)) return false;
        telefono = telefono.Trim();
        if (!PatronTelefono.IsMatch(telefono)) return false;

        int digitos = telefono.Count(char.IsDigit);
        return digitos >= 7 && digitos <= 15;
    }
}

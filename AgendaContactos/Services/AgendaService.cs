using AgendaContactos.Models;

namespace AgendaContactos.Services;

/// <summary>
/// Almacén en memoria compartido por las tres pantallas.
/// No usa base de datos: los datos se pierden al cerrar la aplicación.
/// </summary>
public class AgendaService
{
    private readonly List<Contacto> _contactos = new();

    public IReadOnlyList<Contacto> Contactos => _contactos;

    public AgendaService()
    {
        _contactos.Add(new Contacto { Nombre = "Ana Torres", Telefono = "(313) 335-0230", Correo = "ana.torres@gmail.com", TieneCita = true, DiaCita = "jueves" });
        _contactos.Add(new Contacto { Nombre = "Bruno Martínez", Telefono = "(313) 338-0330", Correo = "bruno.martinez@gmail.com" });
        _contactos.Add(new Contacto { Nombre = "Carla Domínguez", Telefono = "(319) 333-0530", Correo = "carla.d@gmail.com", TieneCita = true, DiaCita = "sábado" });
        _contactos.Add(new Contacto { Nombre = "Daniel Ramírez", Telefono = "(313) 335-0830", Correo = "" });
    }

    public void Agregar(Contacto contacto) => _contactos.Add(contacto);

    public void Eliminar(Contacto contacto) => _contactos.Remove(contacto);

    /// <summary>Busca por nombre, teléfono o correo. Texto vacío = todos. Ordenado por nombre.</summary>
    public IEnumerable<Contacto> Buscar(string? texto)
    {
        string q = (texto ?? string.Empty).Trim();

        IEnumerable<Contacto> resultado = q.Length == 0
            ? _contactos
            : _contactos.Where(c => Contiene(c.Nombre, q) || Contiene(c.Telefono, q) || Contiene(c.Correo, q));

        return resultado.OrderBy(c => c.Nombre, StringComparer.CurrentCultureIgnoreCase);
    }

    private static bool Contiene(string? origen, string q) =>
        origen != null && origen.Contains(q, StringComparison.CurrentCultureIgnoreCase);
}

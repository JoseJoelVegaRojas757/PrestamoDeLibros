using System;

namespace PrestamoDeLibros;

public class Editorial
{
    public int ID { get; set; }
    public string? Nombre { get; set; }
    public string? SitioWeb { get; set; }

    public List<Libro> Libros { get; set; } = new();
}

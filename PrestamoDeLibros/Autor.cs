using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PrestamoDeLibros;

[Table("Autores")]

public class Autor
{
    public int ID { get; set; }
    [Required, MaxLength(50)]

    public string? Nombre { get; set; }
    [Url]
    public string? Apellido { get; set; }

    public List<LibroAutor> LibroAutors { get; set; }
}

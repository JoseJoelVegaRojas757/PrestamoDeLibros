using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PrestamoDeLibros;

public class Libro
{
    public int Id { get; set; }
    //SI IF DETECTA UNA PROPIEDAD LLAMADA ID DE TIPO INT
    //LA UTILIZARA COMO PK Y AUTOMATICAMENTE AL CONVERTIRLA

    [Required, MaxLength(100)]
    public string? Titulo { get; set; }

    [MaxLength(20)]
    public string? ISBN { get; set; }
    [Required]
    public int Edicion { get; set; }

    [Required, MaxLength(400)]
    public string? Sinopsis { get; set; }

    [Required, ForeignKey("FK_Libro_EditorialId_Editorial_Id")]

    public int EditorialId { get; set; }

    [NotMapped]

    public Editorial? Editorial { get; set; } 

    [NotMapped]

    public  List<LibroAutor> Autores { get; set; } = new();
}

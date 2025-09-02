using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace PrestamoDeLibros;

[Table("LibroAutores")]

public class LibroAutor
{
    //DEBES DE FORMAR UNA NUEVA LLAVE PK
    //COMPUESTA POR LAS DOS FK
    //QUE APUNTAN A LAS TABLAS LIBRO Y AUTOR

    [ForeignKey("FK_LibroAutor_LibroId_Libro_Id")]

    public int LibroId { get; set; }

    [ForeignKey("FK_LibroAutor_AutorId_Autor_Id")]

    public int AutorId { get; set; }

    [NotMapped]
    public Libro Libro { get; set; }
    [NotMapped]
    public Autor Autor { get; set; }
}


// See https://aka.ms/new-console-template for more information
using PrestamoDeLibros;

/*
ORM (OBJECT RELATIONAL MAPPING)


*/

var Autor1 = new Autor
{
    Nombre = "LUISA MARCELLA",
    Apellido = "GAXIOLA"
};

var Editorial1 = new Editorial
{
    Nombre = "PEARSON",

};

var Libro1 = new Libro
{
    Titulo = "C# INTERMEDIO",
    Editorial = Editorial1,
};

var Autor2 = new Autor();
Autor2.Nombre = "HONORIO";
Autor2.Apellido = "HARO";
Libro1.Autores.Add(Autor2);




Libro1.Autores.Add(Autor1);
Console.WriteLine($"Libro: {Libro1.Titulo}");
foreach (var autor in Libro1.Autores)
{
    Console.WriteLine($"Autor: {autor.Nombre} {autor.Apellido}");
}

Console.WriteLine($"Editorial: {Libro1.Editorial.Nombre}");
using System;
using Microsoft.EntityFrameworkCore;

namespace PrestamoDeLibros;

public class SqliteDbContext : DbContext
{
    override protected void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        base.OnConfiguring(optionsBuilder);
        optionsBuilder.UseSqlite("Data Source=Db/biblioteca.db");
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<LibroAutor>()
            .HasKey(la => new { la.LibroId, la.AutorId });
    }
}

using ConfeccionesCondor.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConfeccionesCondor.Infrastructure.Persistence;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Empleado> Empleados => Set<Empleado>();
    public DbSet<TipoDocumento> TiposDocumento => Set<TipoDocumento>();
    public DbSet<Area> Areas => Set<Area>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<TipoDocumento>(e =>
        {
            e.HasKey(x => x.Id);
            e.Property(x => x.Nombre).IsRequired().HasMaxLength(30);
            e.HasData(
                new TipoDocumento { Id = 1, Nombre = "CC" },
                new TipoDocumento { Id = 2, Nombre = "TI" },
                new TipoDocumento { Id = 3, Nombre = "CE" },
                new TipoDocumento { Id = 4, Nombre = "PAS" }
            );
        });

        modelBuilder.Entity<Area>(e =>
        {
            e.HasKey(x => x.Id);
            e.Property(x => x.Nombre).IsRequired().HasMaxLength(60);
            e.HasData(
                new Area { Id = 1, Nombre = "Producción" },
                new Area { Id = 2, Nombre = "Diseño" },
                new Area { Id = 3, Nombre = "Logística" },
                new Area { Id = 4, Nombre = "Ventas" }
            );
        });

        modelBuilder.Entity<Empleado>(e =>
        {
            e.HasKey(x => x.Id);
            e.Property(x => x.NumeroDocumento).IsRequired().HasMaxLength(20);
            e.Property(x => x.Nombres).IsRequired().HasMaxLength(100);
            e.Property(x => x.Apellidos).IsRequired().HasMaxLength(100);
            e.HasOne(x => x.TipoDocumento)
              .WithMany()
              .HasForeignKey(x => x.TipoDocumentoId)
              .OnDelete(DeleteBehavior.Restrict);
            e.HasOne(x => x.Area)
              .WithMany()
              .HasForeignKey(x => x.AreaId)
              .OnDelete(DeleteBehavior.Restrict);
        });
    }
}
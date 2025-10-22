using Microsoft.EntityFrameworkCore;
using SimulacroPrueba.Models;

namespace SimulacroPrueba.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) 
    { 
    }

    public DbSet<GestionVuelos> GestionVuelos { get; set; } 
    public DbSet<Pasajeros> Pasajeros { get; set; } 
    public DbSet<ReservasVuelos> ReservasVuelos { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Configuración para la tabla Pasajeros
        modelBuilder.Entity<Pasajeros>(entity =>
        {
            entity.HasKey(p => p.Id);
            entity.HasIndex(p => p.Documento).IsUnique();
            entity.Property(p => p.NombreCompleto).IsRequired().HasMaxLength(100);
            entity.Property(p => p.Documento).IsRequired().HasMaxLength(20);
            entity.Property(p => p.Telefono).HasMaxLength(15);
            entity.Property(p => p.Correo).HasMaxLength(100);
        });

        // Configuración para la tabla GestionVuelos
        modelBuilder.Entity<GestionVuelos>(entity =>
        {
            entity.HasKey(v => v.Id);
            entity.HasIndex(v => v.Codigo).IsUnique();
            entity.Property(v => v.Codigo).IsRequired().HasMaxLength(10);
            entity.Property(v => v.Origen).IsRequired().HasMaxLength(50);
            entity.Property(v => v.Destino).IsRequired().HasMaxLength(50);
            entity.Property(v => v.Salida).IsRequired();
            entity.Property(v => v.Llegada).IsRequired();
            entity.Property(v => v.SillasDisponible).IsRequired();
        });

        // Configuración para la tabla ReservasVuelos y sus relaciones
        modelBuilder.Entity<ReservasVuelos>(entity =>
        {
            entity.HasKey(r => r.Id);
            entity.Property(r => r.NumeroAsiento).IsRequired().HasMaxLength(10);
            entity.Property(r => r.FechaReserva).IsRequired();
            entity.Property(r => r.EstadoReserva).HasMaxLength(20).HasDefaultValue("Confirmada");

            // Relación con Pasajeros (muchos-a-uno)
            entity.HasOne(r => r.DatosPasajero)
                .WithMany(p => p.ListaReservas)
                .HasForeignKey(r => r.PasajeroId)
                .OnDelete(DeleteBehavior.Cascade);

            // Relación con GestionVuelos (muchos-a-uno)
            entity.HasOne(r => r.DatosVuelo)
                .WithMany(v => v.ReservasDelVuelo)
                .HasForeignKey(r => r.VueloId)
                .OnDelete(DeleteBehavior.Cascade);

            // Índice único para asiento por vuelo
            entity.HasIndex(r => new { r.VueloId, r.NumeroAsiento }).IsUnique();
        });
    }
}
    
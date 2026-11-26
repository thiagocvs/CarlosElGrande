using Microsoft.EntityFrameworkCore;
using TurnoFacil.API.Entities;

namespace TurnoFacil.API.Data;

/// <summary>
/// Contexto de Entity Framework Core: representa la sesión con la base TurnoFacilDb.
///
/// Cada DbSet es una tabla. Solo se registran Cliente, Profesional y Turno.
/// Persona NO se registra: por convención EF Core no agrega por su cuenta las
/// clases base, así que no hay tabla "Personas". Las columnas heredadas
/// (Id, Nombre, Apellido) quedan dentro de Clientes y de Profesionales (decisión D2).
/// </summary>
public class TurnoFacilDbContext : DbContext
{
    public TurnoFacilDbContext(DbContextOptions<TurnoFacilDbContext> options)
        : base(options)
    {
    }

    // Se usa "=> Set<T>()" en lugar de "{ get; set; }" para evitar las advertencias
    // de referencias nulas (es la forma que recomienda la documentación de EF Core).
    public DbSet<Cliente> Clientes => Set<Cliente>();
    public DbSet<Profesional> Profesionales => Set<Profesional>();
    public DbSet<Turno> Turnos => Set<Turno>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Aplica todas las clases IEntityTypeConfiguration<T> de la carpeta
        // Data/Configurations (ClienteConfiguration, ProfesionalConfiguration
        // y TurnoConfiguration). Así cada tabla tiene su configuración en un
        // archivo propio y este método queda corto.
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(TurnoFacilDbContext).Assembly);
    }
}

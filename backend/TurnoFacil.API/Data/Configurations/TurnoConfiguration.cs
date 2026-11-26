using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TurnoFacil.API.Entities;

namespace TurnoFacil.API.Data.Configurations;

/// <summary>
/// Configuración Fluent API de la tabla Turnos y de sus dos relaciones:
///   Cliente     1 ──── N Turno
///   Profesional 1 ──── N Turno
/// </summary>
public class TurnoConfiguration : IEntityTypeConfiguration<Turno>
{
    public void Configure(EntityTypeBuilder<Turno> builder)
    {
        builder.ToTable("Turnos");

        builder.HasKey(t => t.Id);

        // DateOnly → columna "date" (solo fecha, sin hora).
        builder.Property(t => t.Fecha)
            .IsRequired();

        // TimeOnly → columna "time". Precisión 0 = sin fracciones de segundo
        // (alcanza con hh:mm:ss para un turno de peluquería).
        builder.Property(t => t.Hora)
            .IsRequired()
            .HasPrecision(0);

        // El enum se guarda como texto ("Pendiente", "Confirmado"...) y no como número,
        // así se entiende al mirar la tabla desde SSMS (decisión D5).
        builder.Property(t => t.Estado)
            .IsRequired()
            .HasConversion<string>()
            .HasMaxLength(20)
            .IsUnicode(false);

        // Relación con Cliente.
        // Restrict: SQL Server rechaza borrar un cliente que tenga turnos (regla 10).
        builder.HasOne(t => t.Cliente)
            .WithMany(c => c.Turnos)
            .HasForeignKey(t => t.ClienteId)
            .OnDelete(DeleteBehavior.Restrict);

        // Relación con Profesional, con la misma restricción.
        builder.HasOne(t => t.Profesional)
            .WithMany(p => p.Turnos)
            .HasForeignKey(t => t.ProfesionalId)
            .OnDelete(DeleteBehavior.Restrict);

        // Índice para la consulta de disponibilidad, que siempre filtra por
        // profesional y fecha. También sirve como índice de la FK ProfesionalId.
        builder.HasIndex(t => new { t.ProfesionalId, t.Fecha });

        // Propiedades calculadas: no son columnas.
        builder.Ignore(t => t.Inicio);
        builder.Ignore(t => t.Fin);
        builder.Ignore(t => t.BloqueaDisponibilidad);
        builder.Ignore(t => t.EsModificable);
    }
}

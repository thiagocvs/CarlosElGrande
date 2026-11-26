using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TurnoFacil.API.Entities;

namespace TurnoFacil.API.Data.Configurations;

/// <summary>Configuración Fluent API de la tabla Profesionales.</summary>
public class ProfesionalConfiguration : IEntityTypeConfiguration<Profesional>
{
    public void Configure(EntityTypeBuilder<Profesional> builder)
    {
        builder.ToTable("Profesionales");

        builder.HasKey(p => p.Id);

        // Columnas heredadas de Persona.
        builder.Property(p => p.Nombre)
            .IsRequired()
            .HasMaxLength(Persona.LongitudMaximaNombre);

        builder.Property(p => p.Apellido)
            .IsRequired()
            .HasMaxLength(Persona.LongitudMaximaNombre);

        // Columna propia.
        builder.Property(p => p.Especialidad)
            .IsRequired()
            .HasMaxLength(Profesional.LongitudMaximaEspecialidad);

        builder.Ignore(p => p.NombreCompleto);

        // La relación con Turnos se configura en TurnoConfiguration.
    }
}

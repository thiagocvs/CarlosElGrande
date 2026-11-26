using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TurnoFacil.API.Entities;

namespace TurnoFacil.API.Data.Configurations;

/// <summary>
/// Configuración Fluent API de la tabla Clientes.
/// Las longitudes salen de las constantes de las entidades, así la base y las
/// validaciones de C# usan siempre los mismos límites.
/// </summary>
public class ClienteConfiguration : IEntityTypeConfiguration<Cliente>
{
    public void Configure(EntityTypeBuilder<Cliente> builder)
    {
        builder.ToTable("Clientes");

        // Clave primaria (int IDENTITY: SQL Server genera el valor).
        builder.HasKey(c => c.Id);

        // Columnas heredadas de Persona.
        builder.Property(c => c.Nombre)
            .IsRequired()
            .HasMaxLength(Persona.LongitudMaximaNombre);

        builder.Property(c => c.Apellido)
            .IsRequired()
            .HasMaxLength(Persona.LongitudMaximaNombre);

        // Columnas propias. IsUnicode(false) → varchar: DNI y teléfono solo usan
        // caracteres básicos y ocupan la mitad que nvarchar.
        builder.Property(c => c.Dni)
            .IsRequired()
            .HasMaxLength(Cliente.LongitudMaximaDni)
            .IsUnicode(false);

        builder.Property(c => c.Telefono)
            .IsRequired()
            .HasMaxLength(Cliente.LongitudMaximaTelefono)
            .IsUnicode(false);

        // Email es string? en la entidad → la columna admite NULL (decisión D7).
        builder.Property(c => c.Email)
            .HasMaxLength(Cliente.LongitudMaximaEmail);

        // DNI único: aunque el servicio lo controla antes de guardar,
        // la base también lo impide (segunda barrera).
        builder.HasIndex(c => c.Dni)
            .IsUnique();

        // Propiedad calculada: no es una columna.
        builder.Ignore(c => c.NombreCompleto);

        // La relación con Turnos se configura en TurnoConfiguration.
    }
}

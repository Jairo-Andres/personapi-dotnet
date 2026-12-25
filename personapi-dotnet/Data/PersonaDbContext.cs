using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using personapi_dotnet.Models.Entities;

namespace personapi_dotnet.Data;

public class PersonaDbContext(DbContextOptions<PersonaDbContext> options) : IdentityDbContext<IdentityUser>(options)
{
    public DbSet<Estudio> Estudios => Set<Estudio>();
    public DbSet<Persona> Personas => Set<Persona>();
    public DbSet<Profesion> Profesions => Set<Profesion>();
    public DbSet<Telefono> Telefonos => Set<Telefono>();

    // Los nombres de claves y restricciones son los del esquema original: cambiarlos obligaría a recrearlas.
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Persona>(entity =>
        {
            entity.ToTable("persona");
            entity.HasKey(e => e.Cc).HasName("PK__persona__3213666D0C8EDE94");
            entity.Property(e => e.Cc).ValueGeneratedNever().HasColumnName("cc");
            entity.Property(e => e.Nombre).HasMaxLength(45).HasColumnName("nombre");
            entity.Property(e => e.Apellido).HasMaxLength(45).HasColumnName("apellido");
            entity.Property(e => e.Genero).HasMaxLength(1).IsUnicode(false).IsFixedLength().HasColumnName("genero");
            entity.Property(e => e.Edad).HasColumnName("edad");
        });

        modelBuilder.Entity<Profesion>(entity =>
        {
            entity.ToTable("profesion");
            entity.HasKey(e => e.Id).HasName("PK__profesio__3213E83FA37B88C0");
            entity.Property(e => e.Id).ValueGeneratedNever().HasColumnName("id");
            entity.Property(e => e.Nom).HasMaxLength(90).HasColumnName("nom");
            entity.Property(e => e.Des).HasColumnName("des");
        });

        modelBuilder.Entity<Estudio>(entity =>
        {
            entity.ToTable("estudios");
            entity.HasKey(e => new { e.IdProf, e.CcPer }).HasName("PK__estudios__FB3F71A6AED01524");
            entity.Property(e => e.IdProf).HasColumnName("id_prof");
            entity.Property(e => e.CcPer).HasColumnName("cc_per");
            entity.Property(e => e.Fecha).HasColumnName("fecha");
            entity.Property(e => e.Univer).HasMaxLength(50).HasColumnName("univer");

            entity.HasOne(e => e.CcPerNavigation).WithMany(p => p.Estudios)
                .HasForeignKey(e => e.CcPer)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_estudio_persona");

            entity.HasOne(e => e.IdProfNavigation).WithMany(p => p.Estudios)
                .HasForeignKey(e => e.IdProf)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK_estudio_profesion");
        });

        modelBuilder.Entity<Telefono>(entity =>
        {
            entity.ToTable("telefono");
            entity.HasKey(e => e.Num).HasName("PK__telefono__DF908D65862EB666");
            entity.Property(e => e.Num).HasMaxLength(15).HasColumnName("num");
            entity.Property(e => e.Oper).HasMaxLength(45).HasColumnName("oper");
            entity.Property(e => e.Duenio).HasColumnName("duenio");

            entity.HasOne(t => t.DuenioNavigation).WithMany(p => p.Telefonos)
                .HasForeignKey(t => t.Duenio)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_telefono_persona");
        });
    }
}

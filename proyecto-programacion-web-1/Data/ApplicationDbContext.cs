using Microsoft.EntityFrameworkCore;
using proyecto_programacion_web_1.Models;

namespace proyecto_programacion_web_1.Data;

/// <summary>
/// Contexto de Entity Framework Core para la plataforma TarijaEmplea en PostgreSQL.
/// </summary>
public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Rol> Roles => Set<Rol>();
    public DbSet<Usuario> Usuarios => Set<Usuario>();
    public DbSet<Empresa> Empresas => Set<Empresa>();
    public DbSet<Postulante> Postulantes => Set<Postulante>();
    public DbSet<Categoria> Categorias => Set<Categoria>();
    public DbSet<Oferta> Ofertas => Set<Oferta>();
    public DbSet<Postulacion> Postulaciones => Set<Postulacion>();
    public DbSet<Habilidad> Habilidades => Set<Habilidad>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Rol>(entity =>
        {
            entity.HasIndex(r => r.Nombre).IsUnique();
        });

        modelBuilder.Entity<Usuario>(entity =>
        {
            entity.HasIndex(u => u.Email).IsUnique();
            entity.HasOne(u => u.Rol)
                .WithMany(r => r.Usuarios)
                .HasForeignKey(u => u.RolId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Empresa>(entity =>
        {
            entity.HasIndex(e => e.UsuarioId).IsUnique();
            entity.HasOne(e => e.Usuario)
                .WithOne(u => u.Empresa)
                .HasForeignKey<Empresa>(e => e.UsuarioId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Postulante>(entity =>
        {
            entity.HasIndex(p => p.UsuarioId).IsUnique();
            entity.HasOne(p => p.Usuario)
                .WithOne(u => u.Postulante)
                .HasForeignKey<Postulante>(p => p.UsuarioId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Categoria>(entity =>
        {
            entity.HasIndex(c => c.Nombre).IsUnique();
        });

        modelBuilder.Entity<Oferta>(entity =>
        {
            entity.HasOne(o => o.Empresa)
                .WithMany(e => e.Ofertas)
                .HasForeignKey(o => o.EmpresaId)
                .OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(o => o.Categoria)
                .WithMany(c => c.Ofertas)
                .HasForeignKey(o => o.CategoriaId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Postulacion>(entity =>
        {
            entity.HasIndex(p => new { p.OfertaId, p.PostulanteId }).IsUnique();
            entity.HasOne(p => p.Oferta)
                .WithMany(o => o.Postulaciones)
                .HasForeignKey(p => p.OfertaId)
                .OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(p => p.Postulante)
                .WithMany(c => c.Postulaciones)
                .HasForeignKey(p => p.PostulanteId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Habilidad>(entity =>
        {
            entity.HasOne(h => h.Postulante)
                .WithMany(p => p.Habilidades)
                .HasForeignKey(h => h.PostulanteId)
                .OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(h => h.Oferta)
                .WithMany(o => o.HabilidadesRequeridas)
                .HasForeignKey(h => h.OfertaId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // Configuración global de precisión para decimales (Salarios/Montos - ODS 8)
        foreach (var entityType in modelBuilder.Model.GetEntityTypes())
        {
            var properties = entityType.GetProperties()
                .Where(p => p.ClrType == typeof(decimal) || p.ClrType == typeof(decimal?));

            foreach (var property in properties)
            {
                property.SetPrecision(18);
                property.SetScale(2);
            }
        }

        // Data Seeding con Fluent API (HasData) para catálogos base
        modelBuilder.Entity<Rol>().HasData(
            new Rol { Id = 1, Nombre = "Administrador", Descripcion = "Audita empresas, categorías, usuarios y métricas globales." },
            new Rol { Id = 2, Nombre = "Reclutador", Descripcion = "Publica vacantes laborales, gestiona postulantes y exporta reportes." },
            new Rol { Id = 3, Nombre = "Postulante", Descripcion = "Administra su perfil, hoja de vida en PDF y postulaciones." }
        );

        modelBuilder.Entity<Categoria>().HasData(
            new Categoria { Id = 1, Nombre = "Tecnología y Sistemas", Descripcion = "Desarrollo de software, soporte técnico, redes y análisis de datos.", Activo = true },
            new Categoria { Id = 2, Nombre = "Administración y Finanzas", Descripcion = "Contabilidad, administración de empresas, caja y auditoría.", Activo = true },
            new Categoria { Id = 3, Nombre = "Ventas y Marketing", Descripcion = "Atención al cliente, ejecutivos comerciales y marketing digital.", Activo = true },
            new Categoria { Id = 4, Nombre = "Logística y Operaciones", Descripcion = "Almacenes, distribución, compras e inventario.", Activo = true },
            new Categoria { Id = 5, Nombre = "Gastronomía y Turismo", Descripcion = "Hotelería, restaurantes, vitivinicultura y atención turística regional.", Activo = true }
        );
    }
}

using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using proyecto_programacion_web_1.Models;
using proyecto_programacion_web_1.Services;

namespace proyecto_programacion_web_1.Data;

/// <summary>
/// Ejecuta migraciones pendientes e inserta datos semilla de roles, usuarios, empresas, ofertas y postulantes.
/// </summary>
public static class DbInitializer
{
    public static async Task InitializeAsync(IServiceProvider serviceProvider, ILogger logger)
    {
        try
        {
            using var scope = serviceProvider.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

            await context.Database.MigrateAsync();

            if (!await context.Roles.AnyAsync())
            {
                context.Roles.AddRange(
                    new Rol { Nombre = "Administrador", Descripcion = "Audita empresas, categorías, usuarios y métricas globales." },
                    new Rol { Nombre = "Reclutador", Descripcion = "Publica vacantes laborales, gestiona postulantes y exporta reportes." },
                    new Rol { Nombre = "Postulante", Descripcion = "Administra su perfil, hoja de vida en PDF y postulaciones." }
                );
                await context.SaveChangesAsync();
            }

            if (!await context.Usuarios.AnyAsync())
            {
                var rolAdmin = await context.Roles.FirstAsync(r => r.Nombre == "Administrador");
                var rolReclutador = await context.Roles.FirstAsync(r => r.Nombre == "Reclutador");
                var rolPostulante = await context.Roles.FirstAsync(r => r.Nombre == "Postulante");
                var hasher = new PasswordHasher<Usuario>();

                var admin = new Usuario
                {
                    NombreCompleto = "Beimar Eliam Flores Quispia",
                    Email = "admin@tarijaemplea.bo",
                    RolId = rolAdmin.Id,
                    Activo = true,
                    FechaCreacion = DateTime.UtcNow
                };
                admin.PasswordHash = hasher.HashPassword(admin, "Admin123!");

                var reclutador1 = new Usuario
                {
                    NombreCompleto = "Lucía Méndez (RR.HH.)",
                    Email = "empresa@tarijaemplea.bo",
                    RolId = rolReclutador.Id,
                    Activo = true,
                    FechaCreacion = DateTime.UtcNow
                };
                reclutador1.PasswordHash = hasher.HashPassword(reclutador1, "Empresa123!");

                var reclutador2 = new Usuario
                {
                    NombreCompleto = "Carlos Aparicio",
                    Email = "bodegas@tarijaemplea.bo",
                    RolId = rolReclutador.Id,
                    Activo = true,
                    FechaCreacion = DateTime.UtcNow
                };
                reclutador2.PasswordHash = hasher.HashPassword(reclutador2, "Empresa123!");

                var postulante1 = new Usuario
                {
                    NombreCompleto = "Camila Ortega Rojas",
                    Email = "postulante@tarijaemplea.bo",
                    RolId = rolPostulante.Id,
                    Activo = true,
                    FechaCreacion = DateTime.UtcNow
                };
                postulante1.PasswordHash = hasher.HashPassword(postulante1, "Postulante123!");

                context.Usuarios.AddRange(admin, reclutador1, reclutador2, postulante1);
                await context.SaveChangesAsync();

                var emp1 = new Empresa
                {
                    UsuarioId = reclutador1.Id,
                    RazonSocial = "Soluciones Digitales del Sur S.R.L.",
                    Nit = "318492014",
                    Sector = "Tecnología y Software",
                    Telefono = "72901122",
                    Direccion = "Av. Las Américas #412, Tarija",
                    Descripcion = "Consultora tecnológica especializada en desarrollo web y automatización para PyMEs del sur del país.",
                    Verificada = true,
                    Activo = true
                };

                var emp2 = new Empresa
                {
                    UsuarioId = reclutador2.Id,
                    RazonSocial = "Bodegas & Viñedos Valle Central",
                    Nit = "1029481019",
                    Sector = "Agroindustria y Comercio",
                    Telefono = "71884455",
                    Direccion = "Ruta al Valle de la Concepción Km 6",
                    Descripcion = "Empresa vitivinícola y comercial con presencia nacional.",
                    Verificada = true,
                    Activo = true
                };

                context.Empresas.AddRange(emp1, emp2);

                var cand1 = new Postulante
                {
                    UsuarioId = postulante1.Id,
                    Ci = "7182934 Tja",
                    Telefono = "75123456",
                    TituloProfesional = "Desarrolladora Web Junior .NET & PostgreSQL",
                    ResumenProfesional = "Egresada de Ingeniería de Sistemas con experiencia en proyectos académicos con ASP.NET Core MVC, SQL y diseño responsivo.",
                    AniosExperiencia = 2,
                    Activo = true
                };
                context.Postulantes.Add(cand1);
                await context.SaveChangesAsync();

                context.Habilidades.AddRange(
                    new Habilidad { PostulanteId = cand1.Id, Nombre = "C#", Nivel = "Intermedio" },
                    new Habilidad { PostulanteId = cand1.Id, Nombre = "PostgreSQL", Nivel = "Intermedio" },
                    new Habilidad { PostulanteId = cand1.Id, Nombre = "ASP.NET Core", Nivel = "Intermedio" },
                    new Habilidad { PostulanteId = cand1.Id, Nombre = "Bootstrap", Nivel = "Avanzado" }
                );
                await context.SaveChangesAsync();
            }

            if (!await context.Categorias.AnyAsync())
            {
                context.Categorias.AddRange(
                    new Categoria { Nombre = "Tecnología y Sistemas", Descripcion = "Desarrollo de software, soporte técnico, redes y análisis de datos.", Activo = true },
                    new Categoria { Nombre = "Administración y Finanzas", Descripcion = "Contabilidad, administración de empresas, caja y auditoría.", Activo = true },
                    new Categoria { Nombre = "Ventas y Marketing", Descripcion = "Atención al cliente, ejecutivos comerciales y marketing digital.", Activo = true },
                    new Categoria { Nombre = "Logística y Operaciones", Descripcion = "Almacenes, distribución, compras e inventario.", Activo = true }
                );
                await context.SaveChangesAsync();
            }

            if (!await context.Ofertas.AnyAsync())
            {
                var empTech = await context.Empresas.FirstAsync(e => e.RazonSocial.Contains("Soluciones"));
                var empBodega = await context.Empresas.FirstAsync(e => e.RazonSocial.Contains("Bodegas"));
                var catTech = await context.Categorias.FirstAsync(c => c.Nombre == "Tecnología y Sistemas");
                var catAdmin = await context.Categorias.FirstAsync(c => c.Nombre == "Administración y Finanzas");
                var catVentas = await context.Categorias.FirstAsync(c => c.Nombre == "Ventas y Marketing");

                var hoy = DateOnly.FromDateTime(DateTime.Today);

                var oferta1 = new Oferta
                {
                    EmpresaId = empTech.Id,
                    CategoriaId = catTech.Id,
                    Titulo = "Desarrollador/a Web Full Stack (.NET + PostgreSQL)",
                    Descripcion = "Buscamos profesional para mantenimiento y desarrollo de plataformas web empresariales en ASP.NET Core MVC y bases de datos relacionales.",
                    Modalidad = "Híbrido",
                    Ubicacion = "Tarija - Cercado",
                    SalarioMin = 4200,
                    SalarioMax = 5800,
                    ExperienciaMinimaAnios = 1,
                    FechaPublicacion = hoy.AddDays(-3),
                    FechaExpiracion = hoy.AddDays(25),
                    Activa = true
                };

                var oferta2 = new Oferta
                {
                    EmpresaId = empTech.Id,
                    CategoriaId = catTech.Id,
                    Titulo = "Soporte Técnico y Redes",
                    Descripcion = "Atención de incidencias de hardware, redes LAN y configuración de estaciones de trabajo.",
                    Modalidad = "Presencial",
                    Ubicacion = "Tarija - Cercado",
                    SalarioMin = 2800,
                    SalarioMax = 3500,
                    ExperienciaMinimaAnios = 1,
                    FechaPublicacion = hoy.AddDays(-5),
                    FechaExpiracion = hoy.AddDays(20),
                    Activa = true
                };

                var oferta3 = new Oferta
                {
                    EmpresaId = empBodega.Id,
                    CategoriaId = catVentas.Id,
                    Titulo = "Ejecutivo/a Comercial Regional",
                    Descripcion = "Gestión de cartera de clientes en supermercados y puntos de venta en Tarija.",
                    Modalidad = "Presencial",
                    Ubicacion = "Tarija - Valle Central",
                    SalarioMin = 3200,
                    SalarioMax = 4800,
                    ExperienciaMinimaAnios = 2,
                    FechaPublicacion = hoy.AddDays(-2),
                    FechaExpiracion = hoy.AddDays(30),
                    Activa = true
                };

                var oferta4 = new Oferta
                {
                    EmpresaId = empBodega.Id,
                    CategoriaId = catAdmin.Id,
                    Titulo = "Asistente Contable y Facturación",
                    Descripcion = "Registro de facturas, conciliaciones bancarias y control documental mensual.",
                    Modalidad = "Remoto",
                    Ubicacion = "Tarija (Teletrabajo)",
                    SalarioMin = 3000,
                    SalarioMax = 3800,
                    ExperienciaMinimaAnios = 1,
                    FechaPublicacion = hoy.AddDays(-1),
                    FechaExpiracion = hoy.AddDays(18),
                    Activa = true
                };

                context.Ofertas.AddRange(oferta1, oferta2, oferta3, oferta4);
                await context.SaveChangesAsync();

                context.Habilidades.AddRange(
                    new Habilidad { OfertaId = oferta1.Id, Nombre = "C#", Nivel = "Intermedio" },
                    new Habilidad { OfertaId = oferta1.Id, Nombre = "PostgreSQL", Nivel = "Intermedio" },
                    new Habilidad { OfertaId = oferta1.Id, Nombre = "ASP.NET Core", Nivel = "Básico" },
                    new Habilidad { OfertaId = oferta2.Id, Nombre = "Redes TCP/IP", Nivel = "Intermedio" },
                    new Habilidad { OfertaId = oferta2.Id, Nombre = "Soporte Windows", Nivel = "Intermedio" },
                    new Habilidad { OfertaId = oferta3.Id, Nombre = "Negociación", Nivel = "Avanzado" },
                    new Habilidad { OfertaId = oferta3.Id, Nombre = "Excel", Nivel = "Intermedio" },
                    new Habilidad { OfertaId = oferta4.Id, Nombre = "Excel", Nivel = "Avanzado" },
                    new Habilidad { OfertaId = oferta4.Id, Nombre = "Contabilidad", Nivel = "Intermedio" }
                );
                await context.SaveChangesAsync();

                var cand = await context.Postulantes
                    .Include(p => p.Habilidades)
                    .FirstOrDefaultAsync();
                if (cand is not null)
                {
                    var ofertaConSkills = await context.Ofertas
                        .Include(o => o.HabilidadesRequeridas)
                        .FirstAsync(o => o.Id == oferta1.Id);

                    context.Postulaciones.Add(new Postulacion
                    {
                        OfertaId = ofertaConSkills.Id,
                        PostulanteId = cand.Id,
                        FechaPostulacion = DateTime.UtcNow.AddDays(-1),
                        Estado = "En revisión",
                        PorcentajeAfinidad = AfinidadService.CalcularAfinidad(ofertaConSkills, cand),
                        NotaReclutador = "Perfil técnico acorde a los requisitos del puesto."
                    });
                    await context.SaveChangesAsync();
                }
            }
        }
        catch (Exception ex)
        {
            logger.LogWarning(ex, "No se pudo conectar o inicializar PostgreSQL al arrancar.");
        }
    }
}

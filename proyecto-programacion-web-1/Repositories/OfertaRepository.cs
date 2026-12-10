using Microsoft.EntityFrameworkCore;
using proyecto_programacion_web_1.Data;
using proyecto_programacion_web_1.Interfaces;
using proyecto_programacion_web_1.Models;

namespace proyecto_programacion_web_1.Repositories;

/// <summary>
/// Implementación EF Core del repositorio de ofertas laborales y habilidades asociadas.
/// </summary>
public class OfertaRepository : Repository<Oferta>, IOfertaRepository
{
    public OfertaRepository(ApplicationDbContext context) : base(context)
    {
    }

    public async Task<IEnumerable<Oferta>> BuscarVigentesAsync(
        string? q = null,
        int? categoriaId = null,
        string? modalidad = null,
        decimal? salarioMin = null)
    {
        var hoy = DateOnly.FromDateTime(DateTime.Today);
        var query = _dbSet
            .AsNoTracking()
            .Include(o => o.Empresa)
            .Include(o => o.Categoria)
            .Include(o => o.HabilidadesRequeridas)
            .Where(o => o.Activa && o.FechaExpiracion >= hoy && o.Empresa != null && o.Empresa.Activo);

        if (!string.IsNullOrWhiteSpace(q))
        {
            var term = q.Trim().ToLower();
            query = query.Where(o =>
                o.Titulo.ToLower().Contains(term) ||
                o.Descripcion.ToLower().Contains(term) ||
                o.Empresa!.RazonSocial.ToLower().Contains(term) ||
                o.HabilidadesRequeridas.Any(h => h.Nombre.ToLower().Contains(term)));
        }

        if (categoriaId.HasValue)
        {
            query = query.Where(o => o.CategoriaId == categoriaId.Value);
        }

        if (!string.IsNullOrWhiteSpace(modalidad))
        {
            query = query.Where(o => o.Modalidad == modalidad);
        }

        if (salarioMin.HasValue && salarioMin.Value > 0)
        {
            query = query.Where(o => o.SalarioMax >= salarioMin.Value);
        }

        return await query.OrderByDescending(o => o.FechaPublicacion).ToListAsync();
    }

    public async Task<Oferta?> GetByIdDetalleAsync(int id) =>
        await _dbSet
            .AsNoTracking()
            .Include(o => o.Empresa)
            .Include(o => o.Categoria)
            .Include(o => o.HabilidadesRequeridas)
            .FirstOrDefaultAsync(o => o.Id == id);

    public async Task<Oferta?> GetByIdConEmpresaAsync(int id) =>
        await _dbSet
            .Include(o => o.Empresa)
            .Include(o => o.HabilidadesRequeridas)
            .FirstOrDefaultAsync(o => o.Id == id);

    public async Task<Oferta?> GetConPostulantesAsync(int ofertaId) =>
        await _dbSet
            .AsNoTracking()
            .Include(o => o.Empresa)
            .Include(o => o.Categoria)
            .Include(o => o.Postulaciones)
                .ThenInclude(p => p.Postulante)!.ThenInclude(c => c!.Usuario)
            .Include(o => o.Postulaciones)
                .ThenInclude(p => p.Postulante)!.ThenInclude(c => c!.Habilidades)
            .FirstOrDefaultAsync(o => o.Id == ofertaId);

    public async Task<IEnumerable<Oferta>> GetParaGestionAsync(int? usuarioReclutadorId = null)
    {
        var query = _dbSet
            .AsNoTracking()
            .Include(o => o.Empresa)
            .Include(o => o.Categoria)
            .Include(o => o.Postulaciones)
            .AsQueryable();

        if (usuarioReclutadorId.HasValue)
        {
            query = query.Where(o => o.Empresa != null && o.Empresa.UsuarioId == usuarioReclutadorId.Value);
        }

        return await query.OrderByDescending(o => o.FechaPublicacion).ToListAsync();
    }

    public async Task<IEnumerable<Oferta>> GetParaReportesAsync(int? usuarioReclutadorId = null)
    {
        var query = _dbSet
            .AsNoTracking()
            .Include(o => o.Empresa)
            .Include(o => o.Categoria)
            .Include(o => o.Postulaciones)
                .ThenInclude(p => p.Postulante)!.ThenInclude(c => c!.Usuario)
            .AsQueryable();

        if (usuarioReclutadorId.HasValue)
        {
            query = query.Where(o => o.Empresa != null && o.Empresa.UsuarioId == usuarioReclutadorId.Value);
        }

        return await query.OrderByDescending(o => o.FechaPublicacion).ToListAsync();
    }

    public async Task SincronizarHabilidadesAsync(int ofertaId, string? habilidadesTexto)
    {
        var anteriores = await _context.Habilidades.Where(h => h.OfertaId == ofertaId).ToListAsync();
        _context.Habilidades.RemoveRange(anteriores);

        if (!string.IsNullOrWhiteSpace(habilidadesTexto))
        {
            var nombres = habilidadesTexto
                .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .Take(15);

            foreach (var nombre in nombres)
            {
                _context.Habilidades.Add(new Habilidad
                {
                    OfertaId = ofertaId,
                    Nombre = nombre,
                    Nivel = "Intermedio"
                });
            }
        }

        await _context.SaveChangesAsync();
    }
}

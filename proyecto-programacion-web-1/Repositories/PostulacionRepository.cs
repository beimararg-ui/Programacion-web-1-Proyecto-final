using Microsoft.EntityFrameworkCore;
using proyecto_programacion_web_1.Data;
using proyecto_programacion_web_1.Interfaces;
using proyecto_programacion_web_1.Models;

namespace proyecto_programacion_web_1.Repositories;

/// <summary>
/// Implementación EF Core del repositorio de postulaciones.
/// </summary>
public class PostulacionRepository : Repository<Postulacion>, IPostulacionRepository
{
    public PostulacionRepository(ApplicationDbContext context) : base(context)
    {
    }

    public async Task<HashSet<int>> GetOfertasPostuladasIdsPorUsuarioAsync(int usuarioId)
    {
        var ids = await _dbSet
            .AsNoTracking()
            .Where(p => p.Postulante != null && p.Postulante.UsuarioId == usuarioId)
            .Select(p => p.OfertaId)
            .ToListAsync();
        return ids.ToHashSet();
    }

    public async Task<int> CountTotalAsync() =>
        await _dbSet.AsNoTracking().CountAsync();

    public async Task<bool> ExistePostulacionAsync(int ofertaId, int postulanteId) =>
        await _dbSet.AsNoTracking().AnyAsync(p => p.OfertaId == ofertaId && p.PostulanteId == postulanteId);

    public async Task<IEnumerable<Postulacion>> GetByPostulanteUsuarioAsync(int usuarioId) =>
        await _dbSet
            .AsNoTracking()
            .Include(p => p.Oferta)!.ThenInclude(o => o!.Empresa)
            .Include(p => p.Oferta)!.ThenInclude(o => o!.Categoria)
            .Where(p => p.Postulante != null && p.Postulante.UsuarioId == usuarioId)
            .OrderByDescending(p => p.FechaPostulacion)
            .ToListAsync();

    public async Task<Postulacion?> GetByIdConEmpresaAsync(int postulacionId) =>
        await _dbSet
            .Include(p => p.Oferta)!.ThenInclude(o => o!.Empresa)
            .FirstOrDefaultAsync(p => p.Id == postulacionId);
}

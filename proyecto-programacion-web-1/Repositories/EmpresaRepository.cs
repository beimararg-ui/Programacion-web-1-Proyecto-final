using Microsoft.EntityFrameworkCore;
using proyecto_programacion_web_1.Data;
using proyecto_programacion_web_1.Interfaces;
using proyecto_programacion_web_1.Models;

namespace proyecto_programacion_web_1.Repositories;

/// <summary>
/// Implementación EF Core del repositorio de empresas reclutadoras.
/// </summary>
public class EmpresaRepository : Repository<Empresa>, IEmpresaRepository
{
    public EmpresaRepository(ApplicationDbContext context) : base(context)
    {
    }

    public async Task<IEnumerable<Empresa>> GetAllConDetallesAsync() =>
        await _dbSet
            .AsNoTracking()
            .Include(e => e.Usuario)
            .Include(e => e.Ofertas)
            .OrderBy(e => e.RazonSocial)
            .ToListAsync();

    public async Task<IEnumerable<Empresa>> GetActivasOrdenadasAsync() =>
        await _dbSet
            .AsNoTracking()
            .Where(e => e.Activo)
            .OrderBy(e => e.RazonSocial)
            .ToListAsync();

    public async Task<Empresa?> GetByUsuarioIdAsync(int usuarioId) =>
        await _dbSet.FirstOrDefaultAsync(e => e.UsuarioId == usuarioId);

    public async Task<int> CountActivasAsync() =>
        await _dbSet.AsNoTracking().CountAsync(e => e.Activo);
}

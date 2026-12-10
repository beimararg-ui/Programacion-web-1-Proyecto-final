using Microsoft.EntityFrameworkCore;
using proyecto_programacion_web_1.Data;
using proyecto_programacion_web_1.Interfaces;
using proyecto_programacion_web_1.Models;

namespace proyecto_programacion_web_1.Repositories;

/// <summary>
/// Implementación EF Core del repositorio de categorías profesionales.
/// </summary>
public class CategoriaRepository : Repository<Categoria>, ICategoriaRepository
{
    public CategoriaRepository(ApplicationDbContext context) : base(context)
    {
    }

    public async Task<IEnumerable<Categoria>> GetAllConOfertasAsync() =>
        await _dbSet
            .AsNoTracking()
            .Include(c => c.Ofertas)
            .OrderBy(c => c.Nombre)
            .ToListAsync();

    public async Task<IEnumerable<Categoria>> GetActivasOrdenadasAsync() =>
        await _dbSet
            .AsNoTracking()
            .Where(c => c.Activo)
            .OrderBy(c => c.Nombre)
            .ToListAsync();

    public async Task<bool> ExisteNombreAsync(string nombre, int? excluirId = null)
    {
        var normalizado = nombre.Trim().ToLower();
        return await _dbSet
            .AsNoTracking()
            .AnyAsync(c => (!excluirId.HasValue || c.Id != excluirId.Value) && c.Nombre.ToLower() == normalizado);
    }
}

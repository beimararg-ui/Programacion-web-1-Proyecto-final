using Microsoft.EntityFrameworkCore;
using proyecto_programacion_web_1.Data;
using proyecto_programacion_web_1.Interfaces;
using proyecto_programacion_web_1.Models;

namespace proyecto_programacion_web_1.Repositories;

/// <summary>
/// Implementación EF Core del repositorio de usuarios sobre ASP.NET Core Identity.
/// </summary>
public class UsuarioRepository : Repository<Usuario>, IUsuarioRepository
{
    public UsuarioRepository(ApplicationDbContext context) : base(context)
    {
    }

    public async Task<IEnumerable<Usuario>> GetAllOrdenadosAsync() =>
        await _dbSet
            .AsNoTracking()
            .OrderBy(u => u.NombreCompleto)
            .ToListAsync();

    public async Task<Usuario?> GetByEmailAsync(string emailNormalizado) =>
        await _dbSet
            .AsNoTracking()
            .FirstOrDefaultAsync(u => u.Email != null && u.Email.ToLower() == emailNormalizado);

    public async Task<bool> ExisteEmailAsync(string emailNormalizado) =>
        await _dbSet
            .AsNoTracking()
            .AnyAsync(u => u.Email != null && u.Email.ToLower() == emailNormalizado);
}

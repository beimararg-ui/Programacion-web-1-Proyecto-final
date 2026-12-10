using Microsoft.EntityFrameworkCore;
using proyecto_programacion_web_1.Data;
using proyecto_programacion_web_1.Interfaces;
using proyecto_programacion_web_1.Models;

namespace proyecto_programacion_web_1.Repositories;

/// <summary>
/// Implementación EF Core del repositorio de usuarios y roles.
/// </summary>
public class UsuarioRepository : Repository<Usuario>, IUsuarioRepository
{
    public UsuarioRepository(ApplicationDbContext context) : base(context)
    {
    }

    public async Task<IEnumerable<Usuario>> GetAllConRolAsync() =>
        await _dbSet
            .AsNoTracking()
            .Include(u => u.Rol)
            .OrderBy(u => u.Rol!.Nombre)
            .ThenBy(u => u.NombreCompleto)
            .ToListAsync();

    public async Task<Usuario?> GetByEmailConRolAsync(string emailNormalizado) =>
        await _dbSet
            .AsNoTracking()
            .Include(u => u.Rol)
            .FirstOrDefaultAsync(u => u.Email.ToLower() == emailNormalizado);

    public async Task<bool> ExisteEmailAsync(string emailNormalizado) =>
        await _dbSet
            .AsNoTracking()
            .AnyAsync(u => u.Email.ToLower() == emailNormalizado);

    public async Task<Rol?> GetRolPorNombreAsync(string nombreRol) =>
        await _context.Roles
            .AsNoTracking()
            .FirstOrDefaultAsync(r => r.Nombre == nombreRol);
}

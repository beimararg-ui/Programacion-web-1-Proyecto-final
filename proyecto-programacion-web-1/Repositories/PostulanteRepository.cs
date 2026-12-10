using Microsoft.EntityFrameworkCore;
using proyecto_programacion_web_1.Data;
using proyecto_programacion_web_1.Interfaces;
using proyecto_programacion_web_1.Models;

namespace proyecto_programacion_web_1.Repositories;

/// <summary>
/// Implementación EF Core del repositorio de perfiles de postulantes y habilidades.
/// </summary>
public class PostulanteRepository : Repository<Postulante>, IPostulanteRepository
{
    public PostulanteRepository(ApplicationDbContext context) : base(context)
    {
    }

    public async Task<Postulante?> GetByUsuarioIdConDetallesAsync(int usuarioId) =>
        await _dbSet
            .Include(p => p.Usuario)
            .Include(p => p.Habilidades)
            .FirstOrDefaultAsync(p => p.UsuarioId == usuarioId);

    public async Task AgregarHabilidadAsync(int postulanteId, string nombre, string nivel)
    {
        await _context.Habilidades.AddAsync(new Habilidad
        {
            PostulanteId = postulanteId,
            Nombre = nombre,
            Nivel = string.IsNullOrWhiteSpace(nivel) ? "Intermedio" : nivel
        });
        await _context.SaveChangesAsync();
    }

    public async Task<bool> EliminarHabilidadAsync(int postulanteId, int habilidadId)
    {
        var hab = await _context.Habilidades
            .FirstOrDefaultAsync(h => h.Id == habilidadId && h.PostulanteId == postulanteId);

        if (hab is null) return false;

        _context.Habilidades.Remove(hab);
        return await _context.SaveChangesAsync() > 0;
    }
}

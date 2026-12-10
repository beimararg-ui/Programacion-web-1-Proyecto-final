using proyecto_programacion_web_1.Models;

namespace proyecto_programacion_web_1.Interfaces;


public interface ICategoriaRepository : IRepository<Categoria>
{
    Task<IEnumerable<Categoria>> GetAllConOfertasAsync();
    Task<IEnumerable<Categoria>> GetActivasOrdenadasAsync();
    Task<bool> ExisteNombreAsync(string nombre, int? excluirId = null);
}

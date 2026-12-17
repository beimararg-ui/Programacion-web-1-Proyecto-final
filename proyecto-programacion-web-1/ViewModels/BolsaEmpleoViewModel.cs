using proyecto_programacion_web_1.Models;

namespace proyecto_programacion_web_1.ViewModels;

/// <summary>
/// Modelo de vista para la bolsa de empleos principal y filtros dinámicos.
/// </summary>
public class BolsaEmpleoViewModel
{
    public bool BaseDatosDisponible { get; set; } = true;
    public int TotalOfertasVigentes { get; set; }
    public int TotalEmpresas { get; set; }
    public int TotalPostulaciones { get; set; }
    public List<ResumenBoxViewModel> Resumen { get; set; } = new();
    public List<Oferta> Ofertas { get; set; } = new();
    public HashSet<int> OfertasPostuladasIds { get; set; } = new();
}

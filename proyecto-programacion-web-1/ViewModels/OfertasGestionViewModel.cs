using proyecto_programacion_web_1.Models;

namespace proyecto_programacion_web_1.ViewModels;

/// <summary>
/// ViewModel para la vista de administración de vacantes con tarjetas de resumen DRY.
/// </summary>
public class OfertasGestionViewModel
{
    public List<ResumenBoxViewModel> Resumen { get; set; } = new();
    public List<Oferta> Ofertas { get; set; } = new();
}

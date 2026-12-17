namespace proyecto_programacion_web_1.ViewModels;

/// <summary>
/// Resultado de consulta LINQ A: ofertas próximas a cerrar ordenadas ascendentemente por fecha.
/// </summary>
public class OfertaPorVencerDto
{
    public int Id { get; set; }
    public string Titulo { get; set; } = string.Empty;
    public DateOnly FechaExpiracion { get; set; }
    public decimal SalarioMax { get; set; }
    public int DiasRestantes => FechaExpiracion.DayNumber - DateOnly.FromDateTime(DateTime.Today).DayNumber;
}

/// <summary>
/// Resultado de consulta LINQ B: proyección directa con carga ansiosa (Include) de categoría y empresa.
/// </summary>
public class OfertaProyeccionDto
{
    public int Id { get; set; }
    public string Titulo { get; set; } = string.Empty;
    public string Empresa { get; set; } = string.Empty;
    public string Categoria { get; set; } = string.Empty;
    public string Modalidad { get; set; } = string.Empty;
    public decimal SalarioMax { get; set; }
}

/// <summary>
/// Resultado de consulta LINQ C: agrupación y valuación de vacantes por categoría.
/// </summary>
public class ResumenCategoriaDto
{
    public int CategoriaId { get; set; }
    public string Categoria { get; set; } = string.Empty;
    public int TotalOfertas { get; set; }
    public int TotalPostulaciones { get; set; }
    public decimal SumaSalariosMax { get; set; }
    public decimal PromedioSalarioMax { get; set; }
}

/// <summary>
/// ViewModel consolidado para el tablero de reportes y consultas LINQ to Entities.
/// </summary>
public class EstadisticasLinqViewModel
{
    public int DiasAlerta { get; set; } = 25;
    public decimal SalarioTope { get; set; } = 5000m;
    public List<OfertaPorVencerDto> OfertasProximasACerrar { get; set; } = new();
    public List<OfertaProyeccionDto> CatalogoProyectado { get; set; } = new();
    public List<ResumenCategoriaDto> ResumenPorCategoria { get; set; } = new();
}

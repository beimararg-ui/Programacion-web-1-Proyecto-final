namespace proyecto_programacion_web_1.ViewModels;

/// <summary>
/// Tarjeta reutilizable de resumen rápido renderizada por _ResumenBox.cshtml.
/// </summary>
public class ResumenBoxViewModel
{
    public string Titulo { get; set; } = string.Empty;
    public string Valor { get; set; } = "0";
    public string Subtitulo { get; set; } = string.Empty;
    public string ColorClase { get; set; } = "primary";
}

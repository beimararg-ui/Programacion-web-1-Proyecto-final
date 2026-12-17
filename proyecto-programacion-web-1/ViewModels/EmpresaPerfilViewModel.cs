using System.ComponentModel.DataAnnotations;

namespace proyecto_programacion_web_1.ViewModels;

public class EmpresaPerfilViewModel
{
    [Required(ErrorMessage = "La razón social es obligatoria.")]
    [StringLength(140, MinimumLength = 3, ErrorMessage = "La razón social debe tener entre 3 y 140 caracteres.")]
    [Display(Name = "Razón Social / Empresa")]
    public string RazonSocial { get; set; } = string.Empty;

    [StringLength(30, ErrorMessage = "El NIT no puede superar los 30 caracteres.")]
    [Display(Name = "NIT")]
    public string? Nit { get; set; }

    [Required(ErrorMessage = "El sector o rubro es obligatorio.")]
    [StringLength(80, MinimumLength = 3, ErrorMessage = "El sector debe tener entre 3 y 80 caracteres.")]
    [Display(Name = "Sector / Rubro")]
    public string Sector { get; set; } = string.Empty;

    [StringLength(30, ErrorMessage = "El teléfono no puede superar los 30 caracteres.")]
    [Display(Name = "Teléfono")]
    public string? Telefono { get; set; }

    [StringLength(200, ErrorMessage = "La dirección no puede superar los 200 caracteres.")]
    [Display(Name = "Dirección (Tarija)")]
    public string? Direccion { get; set; }

    [StringLength(500, ErrorMessage = "La descripción no puede superar los 500 caracteres.")]
    [Display(Name = "Descripción de la Empresa")]
    public string? Descripcion { get; set; }
}

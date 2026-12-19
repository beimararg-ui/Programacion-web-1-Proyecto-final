using System.ComponentModel.DataAnnotations;

namespace proyecto_programacion_web_1.ViewModels;

/// <summary>
/// Registro público de nuevos postulantes o empresas reclutadoras.
/// </summary>
public class RegistroViewModel
{
    [Required(ErrorMessage = "El nombre completo es obligatorio.")]
    [StringLength(120)]
    [Display(Name = "Nombre Completo")]
    public string NombreCompleto { get; set; } = string.Empty;

    [Required(ErrorMessage = "El correo electrónico es obligatorio.")]
    [EmailAddress(ErrorMessage = "Correo inválido.")]
    [StringLength(120)]
    [Display(Name = "Correo Electrónico")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "La contraseña es obligatoria.")]
    [DataType(DataType.Password)]
    [StringLength(100, MinimumLength = 8, ErrorMessage = "La contraseña debe tener al menos 8 caracteres.")]
    [RegularExpression(@"^(?=.*\d).+$", ErrorMessage = "La contraseña debe incluir al menos un número.")]
    [Display(Name = "Contraseña")]
    public string Password { get; set; } = string.Empty;

    [Required]
    [Display(Name = "Tipo de Cuenta")]
    public string TipoCuenta { get; set; } = "Postulante";

    [Display(Name = "Razón Social (si es Empresa)")]
    [StringLength(140)]
    public string? RazonSocial { get; set; }

    [Display(Name = "Sector / Rubro (si es Empresa)")]
    [StringLength(80)]
    public string? Sector { get; set; }
}

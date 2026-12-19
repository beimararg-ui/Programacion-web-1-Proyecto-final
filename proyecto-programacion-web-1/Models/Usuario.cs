using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace proyecto_programacion_web_1.Models;

/// <summary>
/// Usuario autenticable del sistema basado en ASP.NET Core Identity.
/// Se almacena en la tabla AspNetUsers y sus roles en AspNetRoles.
/// </summary>
public class Usuario : IdentityUser<int>
{
    [Required(ErrorMessage = "El nombre completo es obligatorio.")]
    [StringLength(120)]
    [Display(Name = "Nombre Completo")]
    public string NombreCompleto { get; set; } = string.Empty;

    public bool Activo { get; set; } = true;

    public DateTime FechaCreacion { get; set; } = DateTime.UtcNow;

    public virtual Empresa? Empresa { get; set; }
    public virtual Postulante? Postulante { get; set; }
}

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace proyecto_programacion_web_1.Models;

/// <summary>
/// Perfil de empresa reclutadora local asociada a un usuario con rol Reclutador.
/// </summary>
[Table("Empresas")]
public class Empresa
{
    public int Id { get; set; }

    [Required]
    public int UsuarioId { get; set; }
    public virtual Usuario? Usuario { get; set; }

    [Required(ErrorMessage = "La razón social es obligatoria.")]
    [StringLength(140)]
    [Display(Name = "Razón Social / Empresa")]
    public string RazonSocial { get; set; } = string.Empty;

    [StringLength(30)]
    [Display(Name = "NIT")]
    public string? Nit { get; set; }

    [Required(ErrorMessage = "El sector es obligatorio.")]
    [StringLength(80)]
    [Display(Name = "Sector / Rubro")]
    public string Sector { get; set; } = string.Empty;

    [StringLength(30)]
    [Display(Name = "Teléfono")]
    public string? Telefono { get; set; }

    [StringLength(200)]
    [Display(Name = "Dirección (Tarija)")]
    public string? Direccion { get; set; }

    [StringLength(500)]
    [Display(Name = "Descripción")]
    public string? Descripcion { get; set; }

    [Display(Name = "Empresa Verificada")]
    public bool Verificada { get; set; } = true;

    public bool Activo { get; set; } = true;

    public virtual ICollection<Oferta> Ofertas { get; set; } = new HashSet<Oferta>();
}

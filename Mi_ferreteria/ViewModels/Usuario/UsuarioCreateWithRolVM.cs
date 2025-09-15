using System.ComponentModel.DataAnnotations;

namespace Mi_ferreteria.ViewModels.UsuarioVMs;

public class UsuarioCreateWithRolVM
{
    [StringLength(120, ErrorMessage = "Nombre no puede superar 120 caracteres")]
    public string? Nombre { get; set; }

    [StringLength(120, ErrorMessage = "Email no puede superar 120 caracteres")]
    [EmailAddress(ErrorMessage = "Email no tiene un formato válido")]
    public string? Email { get; set; }

    public bool? Activo { get; set; }

    [Display(Name = "Rol inicial")]
    public long? RolId { get; set; }
}


using System.ComponentModel.DataAnnotations;

namespace Mi_ferreteria.ViewModels.UsuarioVMs;

public class UsuarioEditVM
{
    [StringLength(120, ErrorMessage = "Nombre no puede superar 120 caracteres")]
    public string? Nombre { get; set; }

    [StringLength(120, ErrorMessage = "Email no puede superar 120 caracteres")]
    [EmailAddress(ErrorMessage = "Email no tiene un formato válido")]
    public string? Email { get; set; }

    public bool? Activo { get; set; }

    // Roles seleccionados para el usuario
    public List<long> RolIds { get; set; } = new();
}


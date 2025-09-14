using System.ComponentModel.DataAnnotations;

namespace Mi_ferreteria.ViewModels.UsuarioVMs;

public class UsuarioRolesSetVM
{
    [Required]
    [MinLength(0)]
    public List<long> RolIds { get; set; } = new();
}


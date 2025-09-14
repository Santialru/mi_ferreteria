using System.Collections.Generic;

namespace Mi_ferreteria.Models;

public class Usuario
{
    public long IdUsuario { get; set; }
    public string? Nombre { get; set; }
    public string? Email { get; set; }
    public bool? Activo { get; set; }

    public List<UsuarioRol> UsuarioRoles { get; set; } = new();
}


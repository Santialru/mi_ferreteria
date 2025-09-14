using System.Collections.Generic;

namespace Mi_ferreteria.Models;

public class Rol
{
    public long IdRol { get; set; }
    public string? Nombre { get; set; }
    public string? Descripcion { get; set; }

    // public List<UsuarioRol> UsuarioRoles { get; set; } = new();
}


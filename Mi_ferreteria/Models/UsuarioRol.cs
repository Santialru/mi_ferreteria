namespace Mi_ferreteria.Models;

public class UsuarioRol
{
    public long IdUsuario { get; set; }
    public long IdRol { get; set; }

    public Usuario? Usuario { get; set; }
    public Rol? Rol { get; set; }
}


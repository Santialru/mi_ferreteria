using Mi_ferreteria.Models;

namespace Mi_ferreteria.Repository
{
    public interface IUsuarioRepository
    {
        List<Usuario> ListarUsuarios();
        Usuario? ObtenerPorId(long idUsuario);
        bool CrearUsuario(Usuario usuario);
        bool ActualizarUsuario(Usuario usuario);
        bool EliminarUsuario(long idUsuario);
    }
}

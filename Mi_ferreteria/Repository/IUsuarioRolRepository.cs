using Mi_ferreteria.Models;

namespace Mi_ferreteria.Repository;

public interface IUsuarioRolRepository
{
    List<Rol> ListarRolesDeUsuario(long idUsuario);
    bool AsignarRol(long idUsuario, long idRol);
    bool RemoverRol(long idUsuario, long idRol);
    bool ReemplazarRoles(long idUsuario, IEnumerable<long> rolesIds);
}


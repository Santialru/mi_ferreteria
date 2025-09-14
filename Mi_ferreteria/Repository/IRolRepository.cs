using Mi_ferreteria.Models;

namespace Mi_ferreteria.Repository;

public interface IRolRepository
{
    List<Rol> ListarRoles();
    Rol? ObtenerPorId(long idRol);
    bool CrearRol(Rol rol);
    bool ActualizarRol(Rol rol);
    bool EliminarRol(long idRol);
}


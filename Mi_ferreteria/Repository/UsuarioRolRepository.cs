using Mi_ferreteria.Models;
using Npgsql;

namespace Mi_ferreteria.Repository;

public class UsuarioRolRepository : IUsuarioRolRepository
{
    private readonly string _connectionString;

    public UsuarioRolRepository(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("Postgres")
            ?? throw new InvalidOperationException("ConnectionStrings:Postgres no está configurado.");
    }

    public List<Rol> ListarRolesDeUsuario(long idUsuario)
    {
        const string sql = @"SELECT r.id_rol, r.nombre, r.descripcion
                              FROM public.usuariorol ur
                              JOIN public.rol r ON r.id_rol = ur.id_rol
                              WHERE ur.id_usuario = @id
                              ORDER BY r.id_rol";
        var lista = new List<Rol>();
        using var conn = new NpgsqlConnection(_connectionString);
        conn.Open();
        using var cmd = new NpgsqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@id", idUsuario);
        using var reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            lista.Add(new Rol
            {
                IdRol = reader.GetInt64(0),
                Nombre = reader.IsDBNull(1) ? null : reader.GetString(1),
                Descripcion = reader.IsDBNull(2) ? null : reader.GetString(2)
            });
        }
        return lista;
    }

    public bool AsignarRol(long idUsuario, long idRol)
    {
        const string sql = @"INSERT INTO public.usuariorol (id_usuario, id_rol)
                              VALUES (@usuario, @rol)
                              ON CONFLICT (id_usuario, id_rol) DO NOTHING";
        using var conn = new NpgsqlConnection(_connectionString);
        conn.Open();
        using var cmd = new NpgsqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@usuario", idUsuario);
        cmd.Parameters.AddWithValue("@rol", idRol);
        var rows = cmd.ExecuteNonQuery();
        return rows > 0;
    }

    public bool RemoverRol(long idUsuario, long idRol)
    {
        const string sql = @"DELETE FROM public.usuariorol WHERE id_usuario=@usuario AND id_rol=@rol";
        using var conn = new NpgsqlConnection(_connectionString);
        conn.Open();
        using var cmd = new NpgsqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@usuario", idUsuario);
        cmd.Parameters.AddWithValue("@rol", idRol);
        var rows = cmd.ExecuteNonQuery();
        return rows > 0;
    }

    public bool ReemplazarRoles(long idUsuario, IEnumerable<long> rolesIds)
    {
        using var conn = new NpgsqlConnection(_connectionString);
        conn.Open();
        using var tx = conn.BeginTransaction();
        try
        {
            // Borrar existentes
            using (var del = new NpgsqlCommand("DELETE FROM public.usuariorol WHERE id_usuario=@u", conn, tx))
            {
                del.Parameters.AddWithValue("@u", idUsuario);
                del.ExecuteNonQuery();
            }

            // Insertar nuevos
            foreach (var idRol in rolesIds)
            {
                using var ins = new NpgsqlCommand("INSERT INTO public.usuariorol (id_usuario, id_rol) VALUES (@u, @r)", conn, tx);
                ins.Parameters.AddWithValue("@u", idUsuario);
                ins.Parameters.AddWithValue("@r", idRol);
                ins.ExecuteNonQuery();
            }

            tx.Commit();
            return true;
        }
        catch
        {
            tx.Rollback();
            return false;
        }
    }
}


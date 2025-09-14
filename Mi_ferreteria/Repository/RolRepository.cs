using System.Data;
using Mi_ferreteria.Models;
using Npgsql;

namespace Mi_ferreteria.Repository;

public class RolRepository : IRolRepository
{
    private readonly string _connectionString;

    public RolRepository(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("Postgres")
            ?? throw new InvalidOperationException("ConnectionStrings:Postgres no está configurado.");
    }

    public List<Rol> ListarRoles()
    {
        var lista = new List<Rol>();
        const string sql = @"SELECT id_rol, nombre, descripcion FROM public.rol ORDER BY id_rol";
        using var conn = new NpgsqlConnection(_connectionString);
        conn.Open();
        using var cmd = new NpgsqlCommand(sql, conn);
        using var reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            lista.Add(MapRol(reader));
        }
        return lista;
    }

    public Rol? ObtenerPorId(long idRol)
    {
        const string sql = @"SELECT id_rol, nombre, descripcion FROM public.rol WHERE id_rol = @id";
        using var conn = new NpgsqlConnection(_connectionString);
        conn.Open();
        using var cmd = new NpgsqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@id", idRol);
        using var reader = cmd.ExecuteReader();
        if (reader.Read()) return MapRol(reader);
        return null;
    }

    public bool CrearRol(Rol rol)
    {
        const string sql = @"INSERT INTO public.rol (nombre, descripcion)
                             VALUES (@nombre, @descripcion) RETURNING id_rol";
        using var conn = new NpgsqlConnection(_connectionString);
        conn.Open();
        using var cmd = new NpgsqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@nombre", (object?)rol.Nombre ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@descripcion", (object?)rol.Descripcion ?? DBNull.Value);
        var result = cmd.ExecuteScalar();
        if (result is long id)
        {
            rol.IdRol = id; return true;
        }
        if (result is int id32)
        {
            rol.IdRol = id32; return true;
        }
        return false;
    }

    public bool ActualizarRol(Rol rol)
    {
        const string sql = @"UPDATE public.rol SET nombre=@nombre, descripcion=@descripcion WHERE id_rol=@id";
        using var conn = new NpgsqlConnection(_connectionString);
        conn.Open();
        using var cmd = new NpgsqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@nombre", (object?)rol.Nombre ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@descripcion", (object?)rol.Descripcion ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@id", rol.IdRol);
        var rows = cmd.ExecuteNonQuery();
        return rows > 0;
    }

    public bool EliminarRol(long idRol)
    {
        const string sql = @"DELETE FROM public.rol WHERE id_rol = @id";
        using var conn = new NpgsqlConnection(_connectionString);
        conn.Open();
        using var cmd = new NpgsqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@id", idRol);
        var rows = cmd.ExecuteNonQuery();
        return rows > 0;
    }

    private static Rol MapRol(IDataRecord r)
    {
        return new Rol
        {
            IdRol = r.GetInt64(0),
            Nombre = r.IsDBNull(1) ? null : r.GetString(1),
            Descripcion = r.IsDBNull(2) ? null : r.GetString(2)
        };
    }
}


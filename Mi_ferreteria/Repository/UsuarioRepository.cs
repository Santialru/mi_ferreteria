using System.Data;
using Mi_ferreteria.Models;
using Npgsql;

namespace Mi_ferreteria.Repository;

public class UsuarioRepository : IUsuarioRepository
{
    private readonly string _connectionString;

    public UsuarioRepository(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("Postgres")
            ?? throw new InvalidOperationException("ConnectionStrings:Postgres no está configurado.");
    }

    public List<Usuario> ListarUsuarios()
    {
        var usuarios = new List<Usuario>();

        const string sql = @"SELECT id_usuario, nombre, email, activo
                              FROM public.usuario
                              ORDER BY id_usuario";

        using var conn = new NpgsqlConnection(_connectionString);
        conn.Open();
        using var cmd = new NpgsqlCommand(sql, conn);
        using var reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            usuarios.Add(MapUsuario(reader));
        }

        return usuarios;
    }

    public Usuario? ObtenerPorId(long idUsuario)
    {
        const string sql = @"SELECT id_usuario, nombre, email, activo
                              FROM public.usuario
                              WHERE id_usuario = @id";

        using var conn = new NpgsqlConnection(_connectionString);
        conn.Open();
        using var cmd = new NpgsqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@id", idUsuario);
        using var reader = cmd.ExecuteReader();
        if (reader.Read())
        {
            return MapUsuario(reader);
        }

        return null;
    }

    public bool CrearUsuario(Usuario usuario)
    {
        const string sql = @"INSERT INTO public.usuario (nombre, email, activo)
                              VALUES (@nombre, @email, @activo)
                              RETURNING id_usuario";

        using var conn = new NpgsqlConnection(_connectionString);
        conn.Open();
        using var cmd = new NpgsqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@nombre", (object?)usuario.Nombre ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@email", (object?)usuario.Email ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@activo", (object?)usuario.Activo ?? DBNull.Value);

        var result = cmd.ExecuteScalar();
        if (result is long id)
        {
            usuario.IdUsuario = id;
            return true;
        }
        if (result is int id32)
        {
            usuario.IdUsuario = id32;
            return true;
        }
        return false;
    }

    public bool ActualizarUsuario(Usuario usuario)
    {
        const string sql = @"UPDATE public.usuario
                              SET nombre = @nombre, email = @email, activo = @activo
                              WHERE id_usuario = @id";

        using var conn = new NpgsqlConnection(_connectionString);
        conn.Open();
        using var cmd = new NpgsqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@nombre", (object?)usuario.Nombre ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@email", (object?)usuario.Email ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@activo", (object?)usuario.Activo ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@id", usuario.IdUsuario);

        var rows = cmd.ExecuteNonQuery();
        return rows > 0;
    }

    public bool EliminarUsuario(long idUsuario)
    {
        const string sql = @"DELETE FROM public.usuario WHERE id_usuario = @id";

        using var conn = new NpgsqlConnection(_connectionString);
        conn.Open();
        using var cmd = new NpgsqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@id", idUsuario);
        var rows = cmd.ExecuteNonQuery();
        return rows > 0;
    }

    private static Usuario MapUsuario(IDataRecord r)
    {
        return new Usuario
        {
            IdUsuario = r.GetInt64(0),
            Nombre = r.IsDBNull(1) ? null : r.GetString(1),
            Email = r.IsDBNull(2) ? null : r.GetString(2),
            Activo = r.IsDBNull(3) ? (bool?)null : r.GetBoolean(3)
        };
    }
}

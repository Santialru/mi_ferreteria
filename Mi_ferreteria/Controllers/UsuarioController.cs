using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Mi_ferreteria.Models;
using Mi_ferreteria.Repository;
using Mi_ferreteria.ViewModels.UsuarioVMs;

namespace Mi_ferreteria.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UsuarioController : ControllerBase
{
    private readonly IUsuarioRepository _repo;
    private readonly ILogger<UsuarioController> _logger;

    public UsuarioController(IUsuarioRepository repo, ILogger<UsuarioController> logger)
    {
        _repo = repo;
        _logger = logger;
    }

    // GET: api/usuario
    [HttpGet("Listar")]
    public ActionResult<IEnumerable<UsuarioVM>> GetAll()
    {
        try
        {
            _logger.LogInformation("GET /api/usuario - iniciando listado de usuarios");
            var usuarios = _repo.ListarUsuarios();
            var data = usuarios.Select(UsuarioVMMapper.ToVM).ToList();
            _logger.LogInformation("GET /api/usuario - listado OK. Cantidad: {Count}", data.Count);
            return Ok(data);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "GET /api/usuario - error al listar usuarios");
            return StatusCode(500, "Ocurrió un error al listar usuarios.");
        }
    }

    // GET: api/usuario/5
    [HttpGet("ListarPorId/{id:long}")]
    public ActionResult<UsuarioVM> GetById(long id)
    {
        try
        {
            _logger.LogInformation("GET /api/usuario/{Id} - iniciando búsqueda", id);
            var usuario = _repo.ObtenerPorId(id);
            if (usuario is null)
            {
                _logger.LogWarning("GET /api/usuario/{Id} - no encontrado", id);
                return NotFound();
            }
            _logger.LogInformation("GET /api/usuario/{Id} - encontrado", id);
            return Ok(UsuarioVMMapper.ToVM(usuario));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "GET /api/usuario/{Id} - error", id);
            return StatusCode(500, "Ocurrió un error al obtener el usuario.");
        }
    }

    // POST: api/usuario
    [HttpPost ("Crear")]
    public ActionResult<UsuarioVM> Create([FromBody] UsuarioCreateVM vm)
    {
        try
        {
            if (vm is null)
            {
                _logger.LogWarning("POST /api/usuario - body nulo");
                return BadRequest();
            }

            _logger.LogInformation("POST /api/usuario - creando usuario {Nombre} {Email}", vm.Nombre, vm.Email);
            var usuario = UsuarioVMMapper.ToEntity(vm);
            var ok = _repo.CrearUsuario(usuario);
            if (!ok)
            {
                _logger.LogWarning("POST /api/usuario - el repositorio no pudo crear el usuario");
                return Problem("No se pudo crear el usuario.");
            }

            _logger.LogInformation("POST /api/usuario - creado OK con Id {Id}", usuario.IdUsuario);
            var result = UsuarioVMMapper.ToVM(usuario);
            return CreatedAtAction(nameof(GetById), new { id = result.IdUsuario }, result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "POST /api/usuario - error al crear usuario");
            return StatusCode(500, "Ocurrió un error al crear el usuario.");
        }
    }

    // PUT: api/usuario/5
    [HttpPut("Modificar/{id:long}")]
    public IActionResult Update(long id, [FromBody] UsuarioUpdateVM vm)
    {
        try
        {
            if (vm is null)
            {
                _logger.LogWarning("PUT /api/usuario/{Id} - body nulo", id);
                return BadRequest();
            }
            var usuario = new Usuario { IdUsuario = id };
            UsuarioVMMapper.ApplyToEntity(vm, usuario);
            _logger.LogInformation("PUT /api/usuario/{Id} - actualizando usuario", id);
            var ok = _repo.ActualizarUsuario(usuario);
            if (!ok)
            {
                _logger.LogWarning("PUT /api/usuario/{Id} - no encontrado o no actualizado", id);
                return NotFound();
            }
            _logger.LogInformation("PUT /api/usuario/{Id} - actualización exitosa", id);
            return NoContent();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "PUT /api/usuario/{Id} - error", id);
            return StatusCode(500, "Ocurrió un error al actualizar el usuario.");
        }
    }

    // DELETE: api/usuario/5
    [HttpDelete("Borrar/{id:long}")]
    public IActionResult Delete(long id)
    {
        try
        {
            _logger.LogInformation("DELETE /api/usuario/{Id} - eliminando usuario", id);
            var ok = _repo.EliminarUsuario(id);
            if (!ok)
            {
                _logger.LogWarning("DELETE /api/usuario/{Id} - no encontrado", id);
                return NotFound();
            }
            _logger.LogInformation("DELETE /api/usuario/{Id} - eliminación exitosa", id);
            return NoContent();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "DELETE /api/usuario/{Id} - error", id);
            return StatusCode(500, "Ocurrió un error al eliminar el usuario.");
        }
    }
}

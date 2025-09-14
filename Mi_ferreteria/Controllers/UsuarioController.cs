using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Mi_ferreteria.Models;
using Mi_ferreteria.Repository;
using Mi_ferreteria.ViewModels.UsuarioVMs;
using Mi_ferreteria.ViewModels.RolVMs;

namespace Mi_ferreteria.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UsuarioController : ControllerBase
{
    private readonly IUsuarioRepository _repo;
    private readonly IUsuarioRolRepository _usuarioRolRepo;
    private readonly ILogger<UsuarioController> _logger;

    public UsuarioController(IUsuarioRepository repo, IUsuarioRolRepository usuarioRolRepo, ILogger<UsuarioController> logger)
    {
        _repo = repo;
        _usuarioRolRepo = usuarioRolRepo;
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

    // GET: api/usuario/{id}/roles
    [HttpGet("{id:long}/roles")]
    public ActionResult<IEnumerable<RolVM>> GetRolesByUsuario(long id)
    {
        try
        {
            _logger.LogInformation("GET /api/usuario/{Id}/roles - inicio", id);
            var roles = _usuarioRolRepo.ListarRolesDeUsuario(id).Select(RolVMMapper.ToVM).ToList();
            return Ok(roles);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "GET /api/usuario/{Id}/roles - error", id);
            return StatusCode(500, "Ocurrió un error al listar roles del usuario.");
        }
    }

    // PUT: api/usuario/{id}/roles   (reemplaza todos los roles del usuario)
    [HttpPut("{id:long}/roles")]
    public IActionResult SetRoles(long id, [FromBody] UsuarioRolesSetVM vm)
    {
        try
        {
            if (vm is null) return BadRequest();
            var roles = vm.RolIds ?? new List<long>();
            _logger.LogInformation("PUT /api/usuario/{Id}/roles - asignando {Count} roles", id, roles.Count);
            var ok = _usuarioRolRepo.ReemplazarRoles(id, roles);
            if (!ok) return Problem("No se pudieron asignar los roles al usuario.");
            return NoContent();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "PUT /api/usuario/{Id}/roles - error", id);
            return StatusCode(500, "Ocurrió un error al asignar roles al usuario.");
        }
    }

    // POST: api/usuario/{id}/roles/{rolId}
    [HttpPost("{id:long}/roles/{rolId:long}")]
    public IActionResult AddRol(long id, long rolId)
    {
        try
        {
            _logger.LogInformation("POST /api/usuario/{Id}/roles/{RolId}", id, rolId);
            var ok = _usuarioRolRepo.AsignarRol(id, rolId);
            if (!ok) return NoContent(); // ya existía
            return NoContent();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "POST /api/usuario/{Id}/roles/{RolId} - error", id, rolId);
            return StatusCode(500, "Ocurrió un error al asignar el rol al usuario.");
        }
    }

    // DELETE: api/usuario/{id}/roles/{rolId}
    [HttpDelete("{id:long}/roles/{rolId:long}")]
    public IActionResult RemoveRol(long id, long rolId)
    {
        try
        {
            _logger.LogInformation("DELETE /api/usuario/{Id}/roles/{RolId}", id, rolId);
            var ok = _usuarioRolRepo.RemoverRol(id, rolId);
            if (!ok) return NotFound();
            return NoContent();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "DELETE /api/usuario/{Id}/roles/{RolId} - error", id, rolId);
            return StatusCode(500, "Ocurrió un error al quitar el rol del usuario.");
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

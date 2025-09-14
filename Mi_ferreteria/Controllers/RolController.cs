using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Mi_ferreteria.Models;
using Mi_ferreteria.Repository;
using Mi_ferreteria.ViewModels.RolVMs;

namespace Mi_ferreteria.Controllers;

[ApiController]
[Route("api/[controller]")]
public class RolController : ControllerBase
{
    private readonly IRolRepository _repo;
    private readonly ILogger<RolController> _logger;

    public RolController(IRolRepository repo, ILogger<RolController> logger)
    {
        _repo = repo;
        _logger = logger;
    }

    [HttpGet]
    public ActionResult<IEnumerable<RolVM>> GetAll()
    {
        try
        {
            _logger.LogInformation("GET /api/rol - listado");
            var list = _repo.ListarRoles().Select(RolVMMapper.ToVM).ToList();
            return Ok(list);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "GET /api/rol - error");
            return StatusCode(500, "Ocurrió un error al listar roles.");
        }
    }

    [HttpGet("{id:long}")]
    public ActionResult<RolVM> GetById(long id)
    {
        try
        {
            _logger.LogInformation("GET /api/rol/{Id}", id);
            var rol = _repo.ObtenerPorId(id);
            if (rol is null) return NotFound();
            return Ok(RolVMMapper.ToVM(rol));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "GET /api/rol/{Id} - error", id);
            return StatusCode(500, "Ocurrió un error al obtener el rol.");
        }
    }

    [HttpPost]
    public ActionResult<RolVM> Create([FromBody] RolCreateVM vm)
    {
        try
        {
            if (vm is null) return BadRequest();
            var rol = RolVMMapper.ToEntity(vm);
            var ok = _repo.CrearRol(rol);
            if (!ok) return Problem("No se pudo crear el rol");
            return CreatedAtAction(nameof(GetById), new { id = rol.IdRol }, RolVMMapper.ToVM(rol));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "POST /api/rol - error");
            return StatusCode(500, "Ocurrió un error al crear el rol.");
        }
    }

    [HttpPut("{id:long}")]
    public IActionResult Update(long id, [FromBody] RolUpdateVM vm)
    {
        try
        {
            if (vm is null) return BadRequest();
            var rol = new Rol { IdRol = id };
            RolVMMapper.ApplyToEntity(vm, rol);
            var ok = _repo.ActualizarRol(rol);
            if (!ok) return NotFound();
            return NoContent();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "PUT /api/rol/{Id} - error", id);
            return StatusCode(500, "Ocurrió un error al actualizar el rol.");
        }
    }

    [HttpDelete("{id:long}")]
    public IActionResult Delete(long id)
    {
        try
        {
            var ok = _repo.EliminarRol(id);
            if (!ok) return NotFound();
            return NoContent();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "DELETE /api/rol/{Id} - error", id);
            return StatusCode(500, "Ocurrió un error al eliminar el rol.");
        }
    }
}


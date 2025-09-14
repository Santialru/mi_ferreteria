using System.Collections.Generic;

namespace Mi_ferreteria.Models;

public class Sector
{
    public long IdAlmacen { get; set; }
    public long? IdSucursal { get; set; }
    public string? Nombre { get; set; }
    public string? Tipo { get; set; }

    public Sucursal? Sucursal { get; set; }
    public List<Ubicacion> Ubicaciones { get; set; } = new();
    public List<Existencia> Existencias { get; set; } = new();
    public List<MovimientoStock> MovimientosOrigen { get; set; } = new();
    public List<MovimientoStock> MovimientosDestino { get; set; } = new();
}


using System.Collections.Generic;

namespace Mi_ferreteria.Models;

public class Ubicacion
{
    public long IdUbicacion { get; set; }
    public long? IdAlmacen { get; set; }
    public string? Codigo { get; set; }
    public string? Descripcion { get; set; }

    public Sector? Almacen { get; set; }
    public List<Existencia> Existencias { get; set; } = new();
}


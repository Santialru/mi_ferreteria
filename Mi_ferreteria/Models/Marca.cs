using System.Collections.Generic;

namespace Mi_ferreteria.Models;

public class Marca
{
    public long IdMarca { get; set; }
    public string? Nombre { get; set; }

    public List<Producto> Productos { get; set; } = new();
}


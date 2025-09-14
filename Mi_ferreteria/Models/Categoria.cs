using System.Collections.Generic;

namespace Mi_ferreteria.Models;

public class Categoria
{
    public long IdCategoria { get; set; }
    public string? Nombre { get; set; }
    public long? IdPadre { get; set; }

    // public Categoria? Padre { get; set; }
    // public List<Categoria> Hijos { get; set; } = new();
    // public List<Producto> Productos { get; set; } = new();
}


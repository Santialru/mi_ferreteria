using System.Collections.Generic;

namespace Mi_ferreteria.Models;

public class MedioPago
{
    public long IdMedioPago { get; set; }
    public string? Nombre { get; set; }

    public List<PagoRecibo> Pagos { get; set; } = new();
}


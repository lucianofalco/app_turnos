using System;
using System.Collections.Generic;

namespace app_turnos.Models;

public partial class Cliente
{
    public Guid IdCliente { get; set; }

    public Guid IdComercio { get; set; }

    public string? NombreCliente { get; set; }

    public string Telefono { get; set; } = null!;

    public DateTime? FechaRegistro { get; set; }

    public virtual Comercio IdComercioNavigation { get; set; } = null!;

    public virtual ICollection<Turno> Turnos { get; set; } = new List<Turno>();
}

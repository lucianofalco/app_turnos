using System;
using System.Collections.Generic;

namespace app_turnos.Models;

public partial class Usuario
{
    public Guid IdUsuario { get; set; }

    public Guid IdComercio { get; set; }

    public string Email { get; set; } = null!;

    public string PasswordHash { get; set; } = null!;

    public string Rol { get; set; } = null!;

    public string NombreUsuario { get; set; } = null!;

    public DateTime? FechaRegistro { get; set; }

    public virtual Comercio IdComercioNavigation { get; set; } = null!;

    public virtual ICollection<Turno> Turnos { get; set; } = new List<Turno>();
}

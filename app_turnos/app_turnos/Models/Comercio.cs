using System;
using System.Collections.Generic;

namespace app_turnos.Models;

public partial class Comercio
{
    public Guid IdComercio { get; set; }

    public string NombreComercio { get; set; } = null!;

    public string TelefonoWhatsapp { get; set; } = null!;

    public TimeOnly HoraApertura { get; set; }

    public TimeOnly HoraCierre { get; set; }

    public DateTime? FechaRegistro { get; set; }

    public virtual ICollection<Cliente> Clientes { get; set; } = new List<Cliente>();

    public virtual ICollection<Recurso> Recursos { get; set; } = new List<Recurso>();

    public virtual ICollection<Usuario> Usuarios { get; set; } = new List<Usuario>();
}

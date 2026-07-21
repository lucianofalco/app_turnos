using System;
using System.Collections.Generic;

namespace app_turnos.Models;

public partial class Recurso
{
    public Guid IdRecurso { get; set; }

    public Guid IdComercio { get; set; }

    public string NombreRecurso { get; set; } = null!;

    public string? TipoRecurso { get; set; }

    public decimal PrecioBase { get; set; }

    public decimal PorcentajeSena { get; set; }

    public bool? EstaActivo { get; set; }

    public DateTime? FechaRegistro { get; set; }

    public int DuracionTurnoMinutos { get; set; }

    public virtual Comercio IdComercioNavigation { get; set; } = null!;

    public virtual ICollection<Turno> Turnos { get; set; } = new List<Turno>();
}

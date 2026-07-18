using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace app_turnos.Models;

[Table("recurso")]
public partial class Recurso
{
    [Key]
    [Column("id_recurso")]
    public Guid IdRecurso { get; set; }

    [Column("id_comercio")]
    public Guid IdComercio { get; set; }

    [Column("recurso")]
    [StringLength(100)]
    public string NombreRecurso { get; set; } = null!;

    [Column("tipo_recurso")]
    [StringLength(50)]
    public string? TipoRecurso { get; set; }

    [Column("precio_base")]
    [Precision(10, 2)]
    public decimal PrecioBase { get; set; }

    [Column("porcentaje_sena")]
    [Precision(5, 2)]
    public decimal PorcentajeSena { get; set; }

    [Column("esta_activo")]
    public bool? EstaActivo { get; set; }

    [Column("fecha_registro")]
    public DateTime? FechaRegistro { get; set; }

    [ForeignKey("IdComercio")]
    [InverseProperty("Recurso")]
    public virtual Comercio IdComercioNavigation { get; set; } = null!;

    [InverseProperty("IdRecursoNavigation")]
    public virtual ICollection<Turno> Turno { get; set; } = new List<Turno>();

    [Column("duracion_turno_minutos")]
    public int DuracionTurnoMinutos { get; set; }
}

using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace app_turnos.Models;

[Table("comercio")]
[Index("TelefonoWhatsapp", Name = "comercio_telefono_whatsapp_key", IsUnique = true)]
public partial class Comercio
{
    [Key]
    [Column("id_comercio")]
    public Guid IdComercio { get; set; }

    [Column("comercio")]
    [StringLength(150)]
    public string NombreComercio { get; set; } = null!;

    [Column("telefono_whatsapp")]
    [StringLength(20)]
    public string TelefonoWhatsapp { get; set; } = null!;

    [Column("hora_apertura")]
    public TimeOnly HoraApertura { get; set; }

    [Column("hora_cierre")]
    public TimeOnly HoraCierre { get; set; }

    [Column("fecha_registro")]
    public DateTime? FechaRegistro { get; set; }

    [InverseProperty("IdComercioNavigation")]
    public virtual ICollection<Cliente> Cliente { get; set; } = new List<Cliente>();

    [InverseProperty("IdComercioNavigation")]
    public virtual ICollection<Recurso> Recurso { get; set; } = new List<Recurso>();

    [InverseProperty("IdComercioNavigation")]
    public virtual ICollection<Usuario> Usuario { get; set; } = new List<Usuario>();
}

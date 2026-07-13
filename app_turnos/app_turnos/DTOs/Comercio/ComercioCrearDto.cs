using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace app_turnos.DTOs.Comercio
{
    public class ComercioCrearDto
    {
        [Required]
        public string Comercio { get; set; } = string.Empty;

        [Required]
        [StringLength(20)]
        public string TelefonoWhatsapp { get; set; } = string.Empty;

        [Required]
        public TimeOnly HoraApertura { get; set; }

        [Required]
        public TimeOnly HoraCierre { get; set; }

    }
}


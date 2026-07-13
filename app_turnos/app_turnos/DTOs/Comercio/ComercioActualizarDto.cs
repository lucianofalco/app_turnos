using System.ComponentModel.DataAnnotations;

namespace app_turnos.DTOs.Comercio
{
    public class ComercioActualizarDto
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

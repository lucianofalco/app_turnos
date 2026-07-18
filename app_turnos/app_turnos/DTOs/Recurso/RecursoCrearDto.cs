using System.ComponentModel.DataAnnotations;

namespace app_turnos.DTOs.Recurso
{
    public class RecursoCrearDto
    {
        [Required]
        [StringLength(100)]
        public string NombreRecurso { get; set; } = string.Empty;

        [StringLength(50)]
        public string? TipoRecurso { get; set; }

        [Range(0, double.MaxValue)]
        public decimal PrecioBase { get; set; }

        [Range(0, 100)]
        public decimal PorcentajeSena { get; set; }

        [Range(5, 720)]
        public int DuracionTurnoMinutos { get; set; }

        public bool EstaActivo { get; set; } = true;
    }
}

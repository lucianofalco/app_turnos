namespace app_turnos.DTOs.Recurso
{
    public class RecursoListadoDto
    {
        public Guid IdRecurso { get; set; }

        public string NombreRecurso { get; set; } = string.Empty;

        public string? TipoRecurso { get; set; }

        public decimal PrecioBase { get; set; }

        public int DuracionTurnoMinutos { get; set; }

        public bool? EstaActivo { get; set; }
    }
}
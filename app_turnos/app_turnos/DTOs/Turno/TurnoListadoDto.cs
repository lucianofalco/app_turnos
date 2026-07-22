namespace app_turnos.DTOs.Turno
{
    public class TurnoListadoDto
    {
        public Guid IdTurno { get; set; }

        public Guid IdRecurso { get; set; }

        public Guid IdCliente { get; set; }

        public DateTime FechaInicio { get; set; }

        public DateTime FechaFin { get; set; }

        public string EstadoTurno { get; set; } = string.Empty;

        public decimal PrecioTurno { get; set; }
    }
}

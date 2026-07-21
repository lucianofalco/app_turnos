namespace app_turnos.DTOs.Disponibilidad
{
    public class DisponibilidadDto
    {
        public DateTime FechaInicio { get; set; }

        public DateTime FechaFin { get; set; }

        public bool Disponible { get; set; }
    }
}

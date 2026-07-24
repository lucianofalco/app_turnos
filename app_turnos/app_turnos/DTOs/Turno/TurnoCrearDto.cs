namespace app_turnos.DTOs.Turno
{
    public class TurnoCrearDto
    {
        public Guid IdRecurso { get; set; }

        public Guid IdCliente { get; set; }

        //public Guid? IdUsuarioCreador { get; set; }

        public DateTime FechaHoraInicio { get; set; }
    }
}

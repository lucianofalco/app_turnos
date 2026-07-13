namespace app_turnos.DTOs.Comercio
{
    public class ComercioListadoDto
    {
        public Guid IdComercio { get; set; }

        public string Comercio { get; set; } = string.Empty;

        public string TelefonoWhatsapp { get; set; } = string.Empty;
    }

}

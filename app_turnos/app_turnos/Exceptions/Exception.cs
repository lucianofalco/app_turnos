namespace app_turnos.Exceptions
{
    public class AppException : Exception
    {
        public AppException(string mensaje)
            : base(mensaje)
        {
        }
    }
}

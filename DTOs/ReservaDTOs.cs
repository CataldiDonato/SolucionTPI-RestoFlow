namespace DTOs
{
    public class ReservaDTO
    {
        public int Id { get; set; }
        public DateTime Fecha { get; set; }
        public string NombreCliente { get; set; } = string.Empty;
        public string TelefonoCliente { get; set; } = string.Empty;
        public string Estado { get; set; } = string.Empty;
        public string? MotivoCancelacion { get; set; }
    }

    public class CrearReservaDTO
    {
        public DateTime Fecha { get; set; }
        public string NombreCliente { get; set; } = string.Empty;
        public string TelefonoCliente { get; set; } = string.Empty;
    }
}
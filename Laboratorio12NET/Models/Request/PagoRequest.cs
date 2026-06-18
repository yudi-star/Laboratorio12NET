namespace Laboratorio12NET.Models.Request
{
    public class PagoRequest
    {
        public int IdMatricula { get; set; }
        public decimal Monto { get; set; }
        public string MetodoPago { get; set; }
        public string EstadoPago { get; set; }
    }
}

using System.ComponentModel.DataAnnotations;

namespace ParqueaderoUTN.Models
{
    public class RegistroParqueo
    {
        public int Id { get; set; }

        [Required]
        public string Placa { get; set; }

        [Required]
        public string TipoTarifa { get; set; } // "VIP" o "Estándar"
        public DateTime FechaIngreso { get; set; }
        public DateTime? FechaSalida { get; set; }
        public int? HorasCalculadas { get; set; }
        public decimal? MontoCobrado { get; set; }
        public string? MetodoPago { get; set; }
        public string? UsuarioOperador { get; set; }
        public string? Observaciones { get; set; }
    }
}
